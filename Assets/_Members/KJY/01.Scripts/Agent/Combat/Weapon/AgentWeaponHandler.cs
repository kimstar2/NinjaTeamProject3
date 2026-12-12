using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon.Dagger;
using _Members.KJY._01.Scripts.Object.Rotate;
using _TevLib.FeedbackSystem;
using _TevLib.ModuleSystem;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon
{
    public class AgentWeaponHandler : RotateObject , IInitModule
    {
        [SerializeField] private WeaponType firstWeapon;
        [SerializeField] private AbstractWeapon firstWeaponInstance;
        [SerializeField] private List<WeaponDataSO> defaultWeapons;
        
        [Header("Event Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private UnityEvent<DamageData> onAttacked;
        private readonly Dictionary<WeaponType, AbstractWeapon> _weapons = new();
        public IReadOnlyDictionary<WeaponType,AbstractWeapon> Weapons => _weapons;
        public event Action<DamageData> OnKillTarget;
        public event Action OnAttackSuccess;
        public event Action<WeaponDataSO> OnWeaponChanged;
        public AbstractWeapon CurrentWeapon { get; private set; }
        public ModuleOwner ModuleOwner { get; private set; }

        private void Awake()
        {
            if (firstWeaponInstance != null || CurrentWeapon != null) return;
            GameObject nullWeapon = new GameObject();
            nullWeapon.transform.SetParent(transform);
            CurrentWeapon = nullWeapon.AddComponent<NullWeapon>();
        }

        public void Init(ModuleOwner owner)
        {
            ModuleOwner = owner;
            foreach (WeaponDataSO defaultWeapon in defaultWeapons)
                AddWeapon(defaultWeapon);
            if (_weapons.ContainsKey(firstWeapon))
                ChangeWeapon(firstWeapon);
        }

        public void AddWeapon(WeaponDataSO weaponData)
        {
            AbstractWeapon weaponGo = weaponData.WeaponType == firstWeapon && firstWeaponInstance != null
                ? firstWeaponInstance
                : Instantiate(weaponData.Weapon, transform);
            weaponGo.gameObject.SetActive(false);
            weaponGo.SetOwner(ModuleOwner);
            weaponGo.SetWeaponData(weaponData);
            
            _weapons.Add(weaponData.WeaponType,weaponGo);
        }

        public async void ChangeWeapon(WeaponType weaponType)
        {
            try
            {
                if (firstWeaponInstance == null || CurrentWeapon != null)
                    await UniTask.WaitUntil(() => CurrentWeapon is {CanChange: true});

                if (!_weapons.TryGetValue(weaponType, out AbstractWeapon weapon)) return;
                
                if (CurrentWeapon != null)
                {
                    CurrentWeapon.gameObject.SetActive(false);
                    CurrentWeapon.OnAttackSuccess -= HandleAttackSuccess;
                }
                CurrentWeapon = weapon;
                CurrentWeapon.OnAttackSuccess += HandleAttackSuccess;
                CurrentWeapon.Init();
                CurrentWeapon.gameObject.SetActive(true);
                OnWeaponChanged?.Invoke(weapon.WeaponData);
            }
            catch (OperationCanceledException) { }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        private void HandleAttackSuccess(DamageData data)
        {
            if (data.Target is { OwnerAgent: { IsDead: true } })
                OnKillTarget?.Invoke(data);
            OnAttackSuccess?.Invoke();
            onAttacked?.Invoke(data);
        }

        public void Attack(AttackData attackData)
        {
            if (CurrentWeapon is {IsAttacking: true}) return;
            CurrentWeapon?.Attack(attackData);
        }
    }
}
