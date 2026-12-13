using System;
using _Members.KJY._01.Scripts.Player.Stats;
using _TevLib.ModuleSystem;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon
{
    public abstract class AbstractWeapon : MonoBehaviour , IWeapon
    {
        [field:SerializeField] public SpriteRenderer[] WeaponRenderer { get; set; }
        [SerializeField] private UnityEvent onAttackFeedback;
        [SerializeField] private UnityEvent onHitFeedback;
        public ModuleOwner WeaponOwner { get; private set; }
        private AgentStats _ownerStats;
        protected float AttackPower => _ownerStats != null ? _ownerStats.GetStatOrDefault(StatType.AttackPower) : 0f;

        protected DamageData DamageData;
        public event Action<DamageData> OnAttackSuccess;
        public event Action OnBeginAttack;
        public event Action OnEndAttack;
        
        public bool IsAttacking { get; protected set; }
        public bool CanChange { get; protected set; } = true;
        public WeaponDataSO WeaponData {get; private set;}

        public virtual void Init() { }
        public virtual void SetOwner(ModuleOwner moduleOwner)
        {
            WeaponOwner = moduleOwner;
            _ownerStats = moduleOwner.GetModule<AgentStats>();
        }
        
        public void SetWeaponData(WeaponDataSO weaponData)
        {
            WeaponData = weaponData;
        }

        public abstract void Attack(AttackData data);

        protected void PlayAttackFeedback() => onAttackFeedback?.Invoke();

        protected virtual void AttackSuccess()
        {
            OnAttackSuccess?.Invoke(DamageData);
            onHitFeedback?.Invoke();
        }

        protected void BeginAttack() 
            => OnBeginAttack?.Invoke();

        protected void EndAttack() 
            => OnEndAttack?.Invoke();
    }
}
