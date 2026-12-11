using System.Threading;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ModuleSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.TimeService;
using DG.Tweening;
using UnityEngine;

namespace _Members.KJY._01.Scripts.UI.WeaponGroup
{
    public class PlayerWeaponGroup : MonoModule , IAfterInitModule
    {
        [SerializeField] private RectTransform groupRect;
        [SerializeField] private RectTransform rotRect;
        [SerializeField] private WeaponContainer containerPrefab;
        [SerializeField] private TweenMotion changeTween;
        private AgentWeaponHandler _weaponHandler;
        private WeaponContainer _currentContainer;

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
            if (_currentContainer == null)
                _currentContainer = Instantiate(containerPrefab, groupRect);
            _currentContainer.WeaponImage.SetSprite(weaponChanged.WeaponImage);
        }
    }
}