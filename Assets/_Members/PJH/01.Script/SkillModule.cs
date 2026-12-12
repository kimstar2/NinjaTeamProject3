using System;
using System.Threading;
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

        public event Action OnStartSkill;
        public event Action OnEndSkill;
        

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
               !TryPrepareCast(out var first, out var second)) 
                return;
            
            lastSkillTime = Time.time;
            
            first.UseSkill();
            
            if(second != null)
                second.UseSkill();
            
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
               !TryPrepareCast(out var first, out var second)) return;

            OnStartSkill?.Invoke();
            IsUsingSkill = true;

            try
            {
                if (second == null)
                {
                    await first.UseSkillAsync(token);
                }
                else
                {
                    await UniTask.WhenAll(first.UseSkillAsync(token), second.UseSkillAsync(token));
                }

                lastSkillTime = Time.time;
            }
            finally
            {
                IsUsingSkill = false;
            }
        }





        private bool TryPrepareCast(out AbstractSkill first, out AbstractSkill second)
        {
            first = null;
            second = null;
            GameObject target = FindSkillTarget();

            if (skillData.spawnPattern == SpawnPattern.CasterPosition)
            {
                first = SpawnSkillAt(transform.position);

                if (first is ProjectileSkill projectile && target != null)
                {
                    projectile.SetDirection(target.transform.position - first.transform.position);
                }
                
                return first != null;
            }

            if (target == null)
                return false;
            
            Vector3 center = target.transform.position;
            float angle = Random.Range(0, Mathf.PI * 2);
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * skillData.targetOffset;
            
            first = SpawnSkillAt(center + offset);
            if (first == null) return false;
            
            second = SpawnSkillAt(center - offset);
            if (second == null)
            {
                first.EndDestroy();
                return false;
            }

            return true;


        }

        private AbstractSkill SpawnSkillAt(Vector3 position)
        {
            if (skillData.skillPoolItem == null) return null;
            
            IPoolable item = _poolService.Pop(skillData.skillPoolItem);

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