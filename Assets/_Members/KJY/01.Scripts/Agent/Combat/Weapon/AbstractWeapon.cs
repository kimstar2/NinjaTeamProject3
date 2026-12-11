using System;
using _Members.KJY._01.Scripts.Player;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon
{
    public abstract class AbstractWeapon : MonoBehaviour , IWeapon
    {
        [field:SerializeField] public SpriteRenderer[] WeaponRenderer { get; set; }
        public ModuleOwner WeaponOwner { get; private set; }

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
        }
        
        public void SetWeaponData(WeaponDataSO weaponData)
        {
            WeaponData = weaponData;
        }

        public abstract void Attack(AttackData data);

        protected virtual void AttackSuccess() 
            => OnAttackSuccess?.Invoke(DamageData);

        protected void BeginAttack() 
            => OnBeginAttack?.Invoke();

        protected void EndAttack() 
            => OnEndAttack?.Invoke();
    }
}