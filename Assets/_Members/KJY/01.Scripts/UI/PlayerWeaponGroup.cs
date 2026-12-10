using System;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.UI
{
    public class PlayerWeaponGroup : MonoModule , IAfterInitModule
    {
        [SerializeField] private RectTransform rectTransform;
        private AgentWeaponHandler _weaponHandler;

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _weaponHandler = owner.GetModule<AgentWeaponHandler>();
        }
        
        public void AfterInit()
        {
            _weaponHandler.OnWeaponChanged += HandleWeaponChanged;
        }

        private void OnDestroy()
        {
            _weaponHandler.OnWeaponChanged -= HandleWeaponChanged;
        }

        private void HandleWeaponChanged(WeaponDataSO weaponChanged)
        {
        }
    }
}