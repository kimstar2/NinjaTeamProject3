using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Utils;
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
            _moveTween?.Kill();
            _moveTween = null;
        }

        private void HandleKillTarget(DamageData damageData)
        {
            if (!isActiveAndEnabled) return;
            
            onKillFeedback?.PlayAllFeedback();
            _moveTween?.Kill();
            _moveTween = _moduleOwner.transform.DOMove(damageData.Target.OwnerAgent.transform.position, tweenMotion.dur)
                .SetEase(tweenMotion.ease)
                .OnComplete(() =>
                {
                    _moveTween = null;
                });
        }
    }
}
