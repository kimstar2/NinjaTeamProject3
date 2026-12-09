using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon.Dagger;
using _Members.KJY._01.Scripts.Object.Rotate;
using _TevLib.FeedbackSystem;
using _TevLib.ModuleSystem;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon
{
    public class AgentWeaponHandler : RotateObject , IInitModule
    {
        [SerializeField] private FeedbackPlayer attackSuccessFeedback;
        [SerializeField] private WeaponType firstWeapon;
        [SerializeField] private List<WeaponDataSO> defaultWeapons;
        private readonly Dictionary<WeaponType, AbstractWeapon> _weapons = new();
        public event Action OnAttackSuccess;
        public AbstractWeapon CurrentWeapon { get; private set; }
        public ModuleOwner ModuleOwner { get; private set; }

        private void Awake()
        {
            GameObject nullWeapon = new GameObject();
            nullWeapon.transform.SetParent(transform);
            CurrentWeapon = nullWeapon.AddComponent<NullWeapon>();
        }

        public void Init(ModuleOwner owner)
        {
            ModuleOwner = owner;
            foreach (WeaponDataSO defaultWeapon in defaultWeapons)
                AddWeapon(defaultWeapon.WeaponType,defaultWeapon.Weapon);
            ChangeWeapon(firstWeapon);
        }

        public void AddWeapon(WeaponType weaponType,AbstractWeapon weapon)
        {
            AbstractWeapon weaponGo = Instantiate(weapon,transform);
            weaponGo.gameObject.SetActive(false);
            weaponGo.SetOwner(ModuleOwner);
            
            _weapons.Add(weaponType,weaponGo);
        }

        public async void ChangeWeapon(WeaponType weaponType)
        {
            try
            {
                await UniTask.WaitUntil(() => CurrentWeapon is {CanChange: true});

                if (!_weapons.TryGetValue(weaponType, out AbstractWeapon weapon)) return;
                
                CurrentWeapon.gameObject.SetActive(false);
                CurrentWeapon.OnAttackSuccess -= HandleAttackSuccess;
                CurrentWeapon = weapon;
                CurrentWeapon.OnAttackSuccess += HandleAttackSuccess;
                CurrentWeapon.Init();
                CurrentWeapon.gameObject.SetActive(true);
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private void HandleAttackSuccess()
        {
            OnAttackSuccess?.Invoke();
            if (attackSuccessFeedback != null)
                attackSuccessFeedback.PlayAllFeedback();
        }

        public void Attack(AttackData attackData)
        {
            
            if (CurrentWeapon is {IsAttacking: true}) return;
            CurrentWeapon?.Attack(attackData);
        }
    }
}
