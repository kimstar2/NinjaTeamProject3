using System;
using System.Threading;
using _Members.KJY._01.Scripts.Player;
using _Members.NKY.Scripts;
using _Members.NKY.Scripts.Enemy;
using _Members.PJH._01.Script.Skill;
using _TevLib.ModuleSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using Cysharp.Threading.Tasks;
using MoreMountains.Feedbacks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Members.PJH._01.Script
{
    public class SkillModule : MonoModule 
    {
        
        [SerializeField] private SkillDataSO skillData;
        private IPoolingService _poolService;
        public bool CanUseSkill => currentTime >= lastSkillTime + skillData.coolTime;
        public bool IsUsingSkill {get; private set;}
        private float lastSkillTime;
        private float currentTime;

        [SerializeField] private KnockbackFeedBack knockBack;

        public event Action OnStartSkill;
        public event Action OnEndSkill;
        

        private bool UsesHomingBurst =>
            skillData != null &&
            skillData.skillPoolItem != null &&
            skillData.skillPoolItem.prefab != null &&
            skillData.skillPoolItem.prefab.TryGetComponent<HomingBurstSkill>(out _);

        private void Start()
        {
            _poolService = ServiceLocator.GetService<IPoolingService>();
        }

        public void Init(SkillDataSO data)
        {
            skillData = data;
        }

        private void Update()
        {
            currentTime += Time.deltaTime;
        }

        public void Skill()
        {
            if(!CanUseSkill || IsUsingSkill ||
               !TryPrepareCast(allowSceneTarget: true, out var skills))
                return;

            lastSkillTime = Time.time;

            foreach (AbstractSkill skill in skills)
                skill.UseSkill();
            
        }


        private void PlayGun(Vector2 firstDir)
        {
            knockBack.SetKnockbackNoLimit(-firstDir, 3000f);
            knockBack.PlayFeedback();
        }
        
        private void PrepareSkill(AbstractSkill skill)
        {
            skill.transform.position = transform.position;


            if (skill is ProjectileSkill projectile &&
                Owner is AbstractEnemy enemy &&
                enemy.AgentGraphCompo != null &&
                enemy.AgentGraphCompo.BlackboardReference
                    .GetVariableValue<GameObject>("TargetGo", out var target) &&
                target != null)
            {
                projectile.SetDirection(target.transform.position - transform.position);
            }
        }
        

        public async UniTask SkillAsync(CancellationToken token)
        {
            if(!CanUseSkill || IsUsingSkill || token.IsCancellationRequested ||
               !TryPrepareCast(allowSceneTarget: false, out var skills)) return;

            OnStartSkill?.Invoke();
            IsUsingSkill = true;

            try
            {
                if (skills.Length == 1)
                {
                    await skills[0].UseSkillAsync(token);
                }
                else
                {
                    var casts = new UniTask[skills.Length];
                    for (int i = 0; i < skills.Length; i++)
                        casts[i] = skills[i].UseSkillAsync(token);

                    await UniTask.WhenAll(casts);
                }

                lastSkillTime = Time.time;
            }
            finally
            {
                IsUsingSkill = false;
            }
        }





        private bool TryPrepareCast(bool allowSceneTarget, out AbstractSkill[] skills)
        {
            skills = null;
            GameObject target = FindSkillTarget();

            if (skillData.spawnPattern == SpawnPattern.CasterPosition)
            {
                if (skillData.skillPoolItem != null &&
                    skillData.skillPoolItem.prefab != null &&
                    skillData.skillPoolItem.prefab.TryGetComponent<ProjectileSkill>(out var projectilePrefab) &&
                    (skillData.projectileCount > 1 || projectilePrefab.UseScenePoolFallback))
                {
                    if (target == null && allowSceneTarget)
                        target = FindPlayerInScene();

                    return TryPrepareProjectiles(target, out skills);
                }

                AbstractSkill first = SpawnSkillAt(transform.position);
                if (first == null)
                    return false;

                if (first is ProjectileSkill projectile && target != null)
                {
                    projectile.AimAt(target.transform, 0f, skillData.trackTargetDuringCast);
                }
                else if (first is HomingBurstSkill burst && !burst.TrySetTarget(target))
                {
                    burst.EndDestroy();
                    return false;
                }

                skills = new[] { first };
                return true;
            }

            if (target == null)
                return false;

            Vector3 center = target.transform.position;
            float angle = Random.Range(0, Mathf.PI * 2);
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * skillData.targetOffset;

            AbstractSkill left = SpawnSkillAt(center + offset);
            if (left == null)
                return false;

            AbstractSkill right = SpawnSkillAt(center - offset);
            if (right == null)
            {
                left.EndDestroy();
                return false;
            }

            skills = new[] { left, right };
            return true;
        }

        private bool TryPrepareProjectiles(GameObject target, out AbstractSkill[] skills)
        {
            skills = null;
            if (target == null)
                return false;

            Vector3 origin = transform.position;
            Vector2 aim = (Vector2)(target.transform.position - origin);
            if (aim.sqrMagnitude <= Mathf.Epsilon)
                return false;

            int count = Mathf.Clamp(skillData.projectileCount, 1, 32);
            float halfAngle = Mathf.Clamp(skillData.projectileSpreadAngle, 0f, 180f) * 0.5f;
            var shots = new AbstractSkill[count];
            for (int i = 0; i < count; i++)
            {
                AbstractSkill spawned = SpawnSkillAt(origin);
                if (spawned is not ProjectileSkill projectile)
                {
                    spawned?.EndDestroy();
                    for (int j = 0; j < i; j++)
                        shots[j].EndDestroy();

                    return false;
                }

                float offset = count == 1 ? 0f : Mathf.Lerp(-halfAngle, halfAngle, (float)i / (count - 1));
                projectile.AimAt(target.transform, offset, skillData.trackTargetDuringCast);
                
                if(i == (count - 1) / 2 && knockBack != null)
                    projectile.SetLaunchCallBack(PlayGun);
                
                if (i != (count - 1) / 2)
                    projectile.SuppressLaunchFeedback();

                shots[i] = projectile;
            }

            skills = shots;
            return true;
        }

        private GameObject FindPlayerInScene()
        {
            foreach (PlayerController player in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            {
                if (player.gameObject.scene == gameObject.scene)
                    return player.gameObject;
            }

            return null;
        }

        private AbstractSkill SpawnSkillAt(Vector3 position)
        {
            if (skillData.skillPoolItem == null) return null;
            
            IPoolable item = _poolService?.Pop(skillData.skillPoolItem);
            if (item == null && skillData.skillPoolItem.prefab != null &&
                (UsesHomingBurst ||
                 (skillData.skillPoolItem.prefab.TryGetComponent<ProjectileSkill>(out var prefab) &&
                  prefab.UseScenePoolFallback)))
            {
                item = HomingBurstSkill.RentLocal(
                    skillData.skillPoolItem, gameObject.scene, skillData.skillPoolItem.count, out var pool);
                if (item is HomingBurstSkill burst)
                    burst.SetLocalCastPool(pool);
                else if (item is ProjectileSkill projectile)
                    projectile.SetLocalPool(pool);
            }

            if (item is AbstractSkill skill)
            {
                skill.transform.position = position;
                return skill;
            }
            
            if(item != null) _poolService.Push(item);
            return null;
        }


        private GameObject FindSkillTarget()
        {
            if (Owner is AbstractEnemy enemy &&
                enemy.AgentGraphCompo != null &&
                enemy.AgentGraphCompo.
                    BlackboardReference.
                    GetVariableValue<GameObject>
                        ("TargetGo", out var target))
            {
                return target;
            }
            
            return null;
        }

    }
}