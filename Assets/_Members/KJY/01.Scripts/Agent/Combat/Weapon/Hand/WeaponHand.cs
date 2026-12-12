using System;
using _TevLib.ModuleSystem;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon.Hand
{
    public class WeaponHand : AbstractWeapon
    {
        [field:SerializeField] public AgentHand LeftHand { get; private set; }
        [field:SerializeField] public AgentHand RightHand { get; private set; }
        private bool _rightIsLast;
        [SerializeField] private bool useOwnerAttackPower;
        private AgentStats _stats;

        public override void SetOwner(ModuleOwner moduleOwner)
        {
            base.SetOwner(moduleOwner);
            if (useOwnerAttackPower) _stats = moduleOwner.GetModule<AgentStats>();

            LeftHand.OnAttackMotionEnd += HandleAttackMotionEnd;
            RightHand.OnAttackMotionEnd += HandleAttackMotionEnd;
            LeftHand.OnAttackEnd +=  HandleAttackEnd;
            RightHand.OnAttackEnd += HandleAttackEnd;
            LeftHand.OnAttackSuccess += HandleAttackSuccess;
            RightHand.OnAttackSuccess += HandleAttackSuccess;
        }

        private void OnDestroy()
        {
            LeftHand.OnAttackMotionEnd -= HandleAttackMotionEnd;
            RightHand.OnAttackMotionEnd -= HandleAttackMotionEnd;
            LeftHand.OnAttackEnd -=  HandleAttackEnd;
            RightHand.OnAttackEnd -= HandleAttackEnd;
            LeftHand.OnAttackSuccess -= HandleAttackSuccess;
            RightHand.OnAttackSuccess -= HandleAttackSuccess;
        }

        public override void Attack(AttackData data)
        {
            if (!data.IsAttacking) return;
            BeginAttack();
            
            CanChange = false;
            IsAttacking = true;
            
            AgentHand hand = _rightIsLast ? LeftHand : RightHand;
            hand.Attack(data.WorldMousePos, _stats?.GetStatOrDefault(StatType.AttackPower));
            _rightIsLast = !_rightIsLast;
        }
        
        private void HandleAttackEnd()
        {
            EndAttack();
            IsAttacking = false;
        }
        
        private void HandleAttackMotionEnd()
        {
            CanChange = true;
        }

        private void OnDisable()
        {
            IsAttacking = false;
            CanChange = true;
        }
        
        private void HandleAttackSuccess(DamageData damageData)
        {
            DamageData = damageData;
            AttackSuccess();   
        }
    }
}
