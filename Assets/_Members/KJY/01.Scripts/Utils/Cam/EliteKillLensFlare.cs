using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Members.KJY._01.Scripts.Utils.Cam
{
    [Serializable]
    public class EliteKillLensFlare
    {
        [SerializeField] private Volume volume;
        [SerializeField, Min(0f)] private float intensity = 1f;
        [SerializeField, Min(0f)] private float regularMultiplier = 2f;
        [SerializeField] private TweenMotion fade = new TweenMotion { dur = 0.4f, ease = Ease.OutQuad };

        private Tween _pulse;

        public void Play(Color tint)
        {
            if (volume == null || !volume.profile.TryGet(out ScreenSpaceLensFlare flare))
                return;

            Stop();
            float restingIntensity = flare.intensity.value;
            Color restingTint = flare.tintColor.value;
            float restingMultiplier = flare.firstFlareIntensity.value;

            void Apply(float weight)
            {
                flare.intensity.value = Mathf.Lerp(restingIntensity, intensity, weight);
                flare.tintColor.value = Color.Lerp(restingTint, tint, weight);
                flare.firstFlareIntensity.value = Mathf.Lerp(restingMultiplier, regularMultiplier, weight);
            }

            Apply(1f);
            _pulse = DOVirtual.Float(1f, 0f, fade.dur, Apply)
                .SetEase(fade.ease)
                .SetUpdate(true)
                .OnKill(() =>
                {
                    if (flare != null)
                        Apply(0f);
                    _pulse = null;
                });
        }

        public void Stop() => _pulse?.Kill();
    }
}
