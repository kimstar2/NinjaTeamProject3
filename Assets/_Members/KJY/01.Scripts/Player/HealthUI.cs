using System;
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
        [SerializeField] private Slider mainHealthBar;
        [SerializeField] private TweenMotion mainTwMotion;
        [SerializeField] private Slider subHealthBar;
        [SerializeField] private TweenMotion subTwMotion;
        private HealthCompo _healthCompo;
        private Tween _mainHealthBarTw;
        private Tween _subHealthBarTw;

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
            _mainHealthBarTw?.Kill();
            _subHealthBarTw?.Kill();
            
            float healthPer = curHealth / _healthCompo.MaxHealth;
            _mainHealthBarTw = mainHealthBar.DOValue(healthPer, mainTwMotion.dur).SetEase(mainTwMotion.ease);
            _subHealthBarTw = subHealthBar.DOValue(healthPer, subTwMotion.dur).SetEase(subTwMotion.ease);
        }

        private void OnDestroy()
        {
            _healthCompo.OnHealthChanged -= HandleHealthChanged;
        }
    }
}