using _Members.KJY._01.Scripts.Player.Stats.Combo;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Members.KJY._01.Scripts.Utils.Cam
{
    [RequireComponent(typeof(Volume))]
    public class ComboChromaticAberration : MonoBehaviour
    {
        [SerializeField] private ComboStatApplier comboApplier;
        [SerializeField, Range(0f, 1f)] private float peakIntensity = 0.12f;
        [SerializeField] private TweenMotion fade = new TweenMotion { dur = 0.35f, ease = Ease.OutQuad };

        private ChromaticAberration _aberration;
        private float _restingIntensity;
        private Tween _fadeTween;

        private void OnEnable()
        {
            if (comboApplier == null || !GetComponent<Volume>().profile.TryGet(out _aberration))
            {
                Debug.LogError("콤보 효과에 ComboStatApplier와 Volume의 Chromatic Aberration이 필요합니다.", this);
                enabled = false;
                return;
            }

            _restingIntensity = _aberration.intensity.value;
            comboApplier.OnCombo += PlayPulse;
        }

        private void PlayPulse()
        {
            _fadeTween?.Kill();
            _aberration.intensity.value = peakIntensity;
            _fadeTween = DOTween.To(() => _aberration.intensity.value,
                    value => _aberration.intensity.value = value, _restingIntensity, fade.dur)
                .SetEase(fade.ease)
                .SetUpdate(true)
                .OnKill(() => _fadeTween = null);
        }

        private void OnDisable()
        {
            if (comboApplier != null)
                comboApplier.OnCombo -= PlayPulse;

            _fadeTween?.Kill();
            if (_aberration != null)
                _aberration.intensity.value = _restingIntensity;
        }
    }
}
