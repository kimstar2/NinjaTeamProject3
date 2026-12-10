using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _TevLib.FeedbackSystem;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player
{
    public class EnemyStealer : MonoModule , IAfterInitModule
    {
        [SerializeField] private FeedbackPlayer onKillFeedback;
        private ModuleOwner _moduleOwner;
        private AgentWeaponHandler _agentWeaponHandler;

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _agentWeaponHandler = owner.GetModule<AgentWeaponHandler>();
        }
        
        public void AfterInit()
        {
            _agentWeaponHandler.OnKillTarget += HandleKillTarget;
        }

        private void OnDestroy()
        {
            _agentWeaponHandler.OnKillTarget -= HandleKillTarget;
        }

        private void HandleKillTarget(DamageData damageData)
        {
            _moduleOwner.transform.position = damageData.Target.Owner.transform.position;
            onKillFeedback.PlayAllFeedback();
        }
    }
}