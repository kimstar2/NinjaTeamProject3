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
        [SerializeField, Range(0f, 1f)] private float killPeakIntensity = 0.4f;
        [SerializeField] private TweenMotion fade = new TweenMotion { dur = 0.35f, ease = Ease.OutQuad };

        private ChromaticAberration _aberration;
        private float _restingIntensity;
        private Tween _fadeTween;

        private void OnEnable()
        {
            if (!GetComponent<Volume>().profile.TryGet(out _aberration))
            {
                Debug.LogError("Volume의 Chromatic Aberration을 연결해 주세요.", this);
                enabled = false;
                return;
            }

            _restingIntensity = _aberration.intensity.value;
            if (comboApplier != null)
                comboApplier.OnCombo += PlayComboPulse;
        }

        private void PlayComboPulse() => PlayPulse(peakIntensity);

        public void PlayKillPulse() => PlayPulse(killPeakIntensity);

        private void PlayPulse(float peak)
        {
            if (!isActiveAndEnabled || _aberration == null || _aberration.intensity.value > peak)
                return;

            _fadeTween?.Kill();
            _aberration.intensity.value = peak;
            _fadeTween = DOTween.To(() => _aberration.intensity.value,
                    value => _aberration.intensity.value = value, _restingIntensity, fade.dur)
                .SetEase(fade.ease)
                .SetUpdate(true)
                .OnKill(() => _fadeTween = null);
        }

        private void OnDisable()
        {
            if (comboApplier != null)
                comboApplier.OnCombo -= PlayComboPulse;

            _fadeTween?.Kill();
            if (_aberration != null)
                _aberration.intensity.value = _restingIntensity;
        }
    }
}
