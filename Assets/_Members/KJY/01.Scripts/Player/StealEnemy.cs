using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player
{
    public class StealEnemy : MonoModule , IAfterInitModule
    {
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
            // damageData.Target.Owner
        }
    }
}