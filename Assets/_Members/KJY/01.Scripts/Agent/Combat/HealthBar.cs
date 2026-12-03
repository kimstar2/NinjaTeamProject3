using System;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ModuleSystem;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.U2D;

namespace _Members.KJY._01.Scripts.Agent.Combat
{
    public class HealthBar : MonoModule , IAfterInitModule
    {
        [Header("Main Health Bar")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private TweenMotion mainTweenMotion;
        [SerializeField] private Transform mainHealthBarPivot;
        
        [Header("Sub Health Bar")] 
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private TweenMotion subTweenMotion;
        [SerializeField] private Transform subHealthBarPivot;

        private HealthCompo _healthCompo;
        private Sequence _healthBarSeq;
        
        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _healthCompo = owner.GetModule<HealthCompo>();
        }

        public void AfterInit()
        {
            _healthCompo.OnHealthChanged += HandleHealthChanged;
        }

        private void OnDestroy()
        {
            _healthCompo.OnHealthChanged -= HandleHealthChanged;
        }

        private void HandleHealthChanged(float crtHealth)
        {
            _healthBarSeq?.Kill();
            _healthBarSeq = DOTween.Sequence();
            
            _healthBarSeq.Append(mainHealthBarPivot.DOScaleX(crtHealth/_healthCompo.MaxHealth,mainTweenMotion.dur).SetEase(mainTweenMotion.ease));
            _healthBarSeq.Join(subHealthBarPivot.DOScaleX(crtHealth/_healthCompo.MaxHealth,subTweenMotion.dur).SetEase(subTweenMotion.ease));

            Debug.Log("change");
        }
    }
}