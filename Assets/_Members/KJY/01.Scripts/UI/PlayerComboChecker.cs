using System;
using System.Threading;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _Members.KJY._01.Scripts.Utils;
using Cysharp.Threading.Tasks;
using DG.Tweening;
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
        private float _crtComboTime;
        
        [Header("Slider Setting")]
        [SerializeField] private Slider comboSlider;
        [SerializeField] private TweenMotion sliderMotion;
        private Tween _sliderTween;
        
        private CancellationTokenSource _removalCts;
        private bool _hasCombo;

        public bool IsDecrease { get; private set; } = true;
        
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
            comboSlider.value = _crtComboTime > 0f ? _crtComboTime / (baseComboTime - comboApplier.GetCombo() / comboTimePer) : 0f;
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
                        _hasCombo = false;
                        break;
                    }

                    comboSlider.value = 1f;
                    _sliderTween = comboSlider.DOValue(0f,decreaseInterval);
                    await _sliderTween.ToUniTask(cancellationToken: token);
                }
            }
            finally
            {
                _removalCts.Dispose();
                _removalCts = null;
            }
        }
        
        private void HandleAttack()
        {
            _removalCts?.Cancel();
            _crtComboTime = Mathf.Max(0f, baseComboTime - comboApplier.GetCombo() / comboTimePer);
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
