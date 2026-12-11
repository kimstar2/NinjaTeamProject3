using System.Threading;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ModuleSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.TimeService;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

namespace _Members.KJY._01.Scripts.UI.WeaponGroup
{
    public class PlayerWeaponGroup : MonoModule , IAfterInitModule
    {
        [SerializeField] private RectTransform groupRect;
        [SerializeField] private RectTransform rotRect;
        [SerializeField] private WeaponContainer containerPrefab;
        
        [Header("Transition")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private TweenMotion enterChangeTween;
        [SerializeField] private TweenMotion exitChangeTween;
        private AgentWeaponHandler _weaponHandler;
        private WeaponContainer _currentContainer;
        private Sequence _changeSeq;
        private WeaponDataSO _beforeData;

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
            
            if (weaponChanged == _beforeData) return;   
                
            ChangeMotion(weaponChanged);
            _beforeData = weaponChanged;
        }

        private void ChangeMotion(WeaponDataSO weaponData)
        {
            _changeSeq?.Kill();
            _changeSeq = DOTween.Sequence();
            
            _currentContainer.UIEffect.transitionTextureSpeed = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
            
            _changeSeq.Append(DOTween.To(() => _currentContainer.UIEffect.transitionRate,
                x => _currentContainer.UIEffect.transitionRate = x,1f,enterChangeTween.dur).SetEase(enterChangeTween.ease));  
            _changeSeq.AppendCallback(() =>
            {
                _currentContainer.WeaponImage.SetSprite(weaponData.WeaponImage);
                _currentContainer.UIEffect.transitionTextureOffset = Vector2.one * Random.Range(-100f, 100f);
                _currentContainer.UIEffect.transitionTextureSpeed = new Vector2(Random.Range(-1f,1f), Random.Range(-1f,1f));
                _currentContainer.UIEffect.transitionColor = weaponData.WeaponColor;
            });
            _changeSeq.Append(DOTween.To(() => _currentContainer.UIEffect.transitionRate,
                x => _currentContainer.UIEffect.transitionRate = x,0f,exitChangeTween.dur).SetEase(exitChangeTween.ease));
            
        }
    }
}