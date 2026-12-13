using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Net.NetworkInformation;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon.Dagger;
using _Members.KJY._01.Scripts.Object.Rotate;
using _Members.KJY._01.Scripts.Player;
using _Members.NKY.Scripts.Enemy.Ghost;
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
            GameObject nullWeapon = new GameObject();
            nullWeapon.transform.SetParent(transform);
            CurrentWeapon = nullWeapon.AddComponent<NullWeapon>();
        }

        public void Init(ModuleOwner owner)
        {
            ModuleOwner = owner;
            foreach (WeaponDataSO defaultWeapon in defaultWeapons)
                AddWeapon(defaultWeapon);
            ChangeWeapon(firstWeapon);
        }

        public void AddWeapon(WeaponDataSO weaponData)
        {
            AbstractWeapon weaponGo = Instantiate(weaponData.Weapon,transform);
            weaponGo.gameObject.SetActive(false);
            weaponGo.SetOwner(ModuleOwner);
            weaponGo.SetWeaponData(weaponData);

            if (_weapons.ContainsKey(weaponData.WeaponType)) // 딕셔너리, 키 이름은 코드에 맞게
                return;

            _weapons.Add(weaponData.WeaponType,weaponGo);
        }

        private bool _init;
        public async void ChangeWeapon(WeaponType weaponType)
        {
            try
            {
                if (!_init)
                    await UniTask.WaitUntil(() => CurrentWeapon is {CanChange: true});
                _init = true;
                    
                if (!_weapons.TryGetValue(weaponType, out AbstractWeapon weapon)) return;
                
                CurrentWeapon.gameObject.SetActive(false);
                CurrentWeapon.OnAttackSuccess -= HandleAttackSuccess;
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
