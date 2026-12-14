using System.Collections.Generic;
using _TevLib.ServiceLocatorSystem.PoolService;
using _Members.JJW._01.Code;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Utils;
using _Members.KJY._01.Scripts.Utils.Cam;
using _Members.NKY.Scripts.Enemy;
using _Members.NKY.Scripts.Enemy.Ghost;
using _TevLib.FeedbackSystem;
using _TevLib.ModuleSystem;
using DG.Tweening;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player
{
    public class EnemyStealer : MonoModule , IAfterInitModule
    {
        [SerializeField] private FeedbackPlayer onKillFeedback;
        [SerializeField] private FeedbackPlayer onKillSoulFeedback;
        [SerializeField] private TweenMotion tweenMotion;
        [SerializeField] private EliteVignetteColorsSO eliteColors;
        [SerializeField] private EliteKillLensFlare lensFlare = new();
        [SerializeField] private ComboChromaticAberration chromaticAberration;
        private ModuleOwner _moduleOwner;
        private AgentWeaponHandler _agentWeaponHandler;
        private Tween _moveTween;

        // 스킬은 Awake에서 부모 플레이어와 무기를 연결하므로 플레이어별 풀을 사용한다.
        private readonly Dictionary<PlayerSkills, Pool> _pools = new();
        private readonly List<(PlayerSkills skill, Pool pool)> _casts = new();

        private void CastStolenSkill(PlayerSkills prefab)
        {
            if (!_pools.TryGetValue(prefab, out Pool pool))
            {
                pool = new Pool(prefab, transform, prefab.Item.count);
                _pools.Add(prefab, pool);
            }

            var skill = (PlayerSkills)pool.Pop();
            skill.ResetItem();
            _casts.Add((skill, pool));
            skill.UseSkill();
        }

        private void LateUpdate()
        {
            for (int i = _casts.Count - 1; i >= 0; i--)
            {
                var (skill, pool) = _casts[i];
                if (!skill.CanReturnToPool) continue;

                _casts.RemoveAt(i);
                pool.Push(skill);
            }
        }

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _moduleOwner = owner;
            _agentWeaponHandler = owner.GetModule<AgentWeaponHandler>();
        }
        
        public void AfterInit()
        {
            _agentWeaponHandler.OnKillTarget += HandleKillTarget;
        }

        private void OnDestroy()
        {
            if (_agentWeaponHandler != null)
                _agentWeaponHandler.OnKillTarget -= HandleKillTarget;
        }

        private void OnDisable()
        {
            lensFlare.Stop();
            _moveTween?.Kill();
            _moveTween = null;
        }

        private void HandleKillTarget(DamageData damageData)
        {
            if (!isActiveAndEnabled) return;

            var target = damageData.Target.OwnerAgent;
            chromaticAberration?.PlayKillPulse();
            if (_agentWeaponHandler.CurrentWeapon.WeaponData.WeaponType == WeaponType.Punch && target is Ghost enemy)
            {
                EnemyDataSo data = enemy.Data;
                if (data != null && data.CanStealSkill)
                {
                    CastStolenSkill(data.playerSkillPrefab);
                    onKillSoulFeedback?.PlayAllFeedback();
                    if (eliteColors != null && eliteColors.TryGetColor(data.eliteElemental, out Color color))
                        lensFlare.Play(color);
                }
            }

            onKillFeedback?.PlayAllFeedback();
            _moveTween?.Kill();
            _moveTween = _moduleOwner.transform.DOMove(target.transform.position, tweenMotion.dur)
                .SetEase(tweenMotion.ease)
                .OnComplete(() =>
                {
                    _moveTween = null;
                });
        }
    }
}
