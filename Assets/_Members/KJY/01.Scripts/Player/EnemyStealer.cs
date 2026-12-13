using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Utils;
using _Members.KJY._01.Scripts.Utils.Cam;
using _Members.NKY.Scripts.Enemy;
using _TevLib.FeedbackSystem;
using _TevLib.ModuleSystem;
using DG.Tweening;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player
{
    public class EnemyStealer : MonoModule , IAfterInitModule
    {
        [SerializeField] private FeedbackPlayer onKillFeedback;
        [SerializeField] private TweenMotion tweenMotion;
        [SerializeField] private EliteVignetteColorsSO eliteColors;
        [SerializeField] private EliteKillLensFlare lensFlare = new();
        [SerializeField] private ComboChromaticAberration chromaticAberration;
        private ModuleOwner _moduleOwner;
        private AgentWeaponHandler _agentWeaponHandler;
        private Tween _moveTween;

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
            if (target is AbstractEnemy enemy)
            {
                EnemyDataSo data = enemy.EnemyData;
                if (data != null && data.isElite && eliteColors != null &&
                    eliteColors.TryGetColor(data.eliteElemental, out Color color))
                {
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
