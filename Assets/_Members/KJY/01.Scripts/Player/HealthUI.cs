using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ModuleSystem;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.KJY._01.Scripts.Player
{
    public class HealthUI : MonoModule , IAfterInitModule
    {
        [SerializeField] private Slider healthBarSlider;
        [SerializeField] private TweenMotion tweenMotion;
        private HealthCompo _healthCompo;
        private Tween _healthBarTween;

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);

            _healthCompo = owner.GetModule<HealthCompo>();
        }


        public void AfterInit()
        {
            _healthCompo.OnHealthChanged += HandleHealthChanged;
        }

        private void HandleHealthChanged(float curHealth)
        {
            _healthBarTween?.Kill();
            _healthBarTween = healthBarSlider.DOValue(curHealth, 0.5f);
        }
    }
}