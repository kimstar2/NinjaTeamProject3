using System;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.NKY.Scripts.Enemy
{
    public abstract class AbstractEnemy : AbstractAgent
    {
        [SerializeField] private MMF_Player hitFlash;
        
        public AstarMovementModule MoveCompo { get; private set; }
        public AgentWeaponHandler WeaponCompo {get; private set;}
        protected DamageData _damageData = new DamageData(1, Vector2.zero);


        protected override void InitializeModules()
        {
            base.InitializeModules();
            MoveCompo = GetModule<AstarMovementModule>();
            WeaponCompo = GetModule<AgentWeaponHandler>();
        }

        protected override void HandleDamageApplied(DamageData dmgData)
        {
            base.HandleDamageApplied(dmgData);

            if (hitFlash == null) return;
            hitFlash.PlayFeedbacks();
        }
    }
}
