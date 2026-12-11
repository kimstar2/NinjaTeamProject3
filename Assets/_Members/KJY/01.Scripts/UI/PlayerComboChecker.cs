using System;
using System.Threading;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _Members.KJY._01.Scripts.Utils;
using Coffee.UIEffects;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.KJY._01.Scripts.UI
{
    public class PlayerComboChecker : MonoBehaviour
    {
        [SerializeField] private ComboStatApplier comboApplier;
        [SerializeField] private float baseComboTime = 5f;
        [SerializeField] private float decreaseInterval = 0.1f;
        [SerializeField] private float comboTimePer = 200f;
        [SerializeField] private float minComboTime;
        private float _crtComboTime;
        
        [Header("Slider Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private Slider comboSlider;
        [SerializeField] private TweenMotion sliderMotion;
        private Tween _sliderTween;
        private CancellationTokenSource _removalCts;

        [Header("Effect Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private UIEffect[] uiEffects;
        [SerializeField] private float onEffectValue;
        [SerializeField] private TweenMotion onTweenMotion;
        [SerializeField] private TweenMotion offTweenMotion;
        private Tween[] _effectTween;
        
        private bool _hasCombo;

        public bool IsDecrease { get; private set; } = true;

        private void Awake()
        {
            _effectTween = new Tween[uiEffects.Length];
        }

        private void Start()
        {
            comboApplier.OnCombo += HandleAttack;
        }

        private void OnDisable()
        {
            _removalCts?.Cancel();
        }

        private void OnDestroy()
        {
            comboApplier.OnCombo -= HandleAttack;
            _sliderTween?.Kill();
        }
        
        private void Update()
        {
            if (!IsDecrease || !_hasCombo || _removalCts != null || _sliderTween.IsActive()) return;

            _crtComboTime = Mathf.Max(0f, _crtComboTime - Time.deltaTime);
            comboSlider.value = _crtComboTime > 0f ? _crtComboTime / Mathf.Max(minComboTime, baseComboTime - comboApplier.GetCombo() / comboTimePer) : 0f;
            if (_crtComboTime <= 0f)
                RemoveModifiersAtIntervalAsync().Forget();
        }

        private async UniTask RemoveModifiersAtIntervalAsync()
        {
            _removalCts = new CancellationTokenSource();
            CancellationToken token = _removalCts.Token;
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (!comboApplier.RemoveModifiers())
                    {
                        UIEffectSet(offTweenMotion,0f);
                        _hasCombo = false;
                        break;
                    }

                    float combo = comboApplier.GetCombo();
                    comboSlider.value = 1f;
                    _sliderTween = combo < 1f ? comboSlider.DOValue(0f,decreaseInterval) : comboSlider.DOValue(0f,decreaseInterval/(combo/10));
                    await _sliderTween.ToUniTask(cancellationToken: token);
                }
            }
            finally
            {
                _removalCts.Dispose();
                _removalCts = null;
            }
        }

        private void UIEffectSet(TweenMotion tm, float value)
        {
            for (int i = 0; i < uiEffects.Length; i++)
            {
                _effectTween[i]?.Kill();
                
                var i1 = i; // 노란줄 제거용
                _effectTween[i] = DOTween.To(() => uiEffects[i1].transitionWidth, x => uiEffects[i1].transitionWidth = x, value , onTweenMotion.dur)
                    .SetEase(tm.ease);
            }
        }

        private void HandleAttack()
        {
            if (!_hasCombo)
                UIEffectSet(onTweenMotion, onEffectValue);
            _removalCts?.Cancel();
            _crtComboTime = Mathf.Max(minComboTime, baseComboTime - comboApplier.GetCombo() / comboTimePer);
            _hasCombo = true;
            SetTween();
        }


        private void SetTween()
        {
            _sliderTween?.Kill();
            _sliderTween = comboSlider.DOValue(1f,sliderMotion.dur).SetEase(sliderMotion.ease);
        }
    }
}
