using _Members.KJY._01.Scripts.Agent.Combat;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Members.KJY._01.Scripts.Utils.Cam
{
    [RequireComponent(typeof(Volume))]
    public class PlayerHealthVignette : MonoBehaviour
    {
        [SerializeField] private HealthCompo playerHealth;
        [SerializeField] private Gradient vignetteByHealth = new Gradient
        {
            colorKeys = new[]
            {
                new GradientColorKey(new Color(0.65f, 0.02f, 0.04f), 0f),
                new GradientColorKey(new Color(1f, 0.22f, 0.18f), 1f)
            },
            alphaKeys = new[] { new GradientAlphaKey(0.45f, 0f), new GradientAlphaKey(0f, 1f) }
        };

        [SerializeField] private float boostDivide;
        [SerializeField] private float recoveryInstanceMulti;
        [SerializeField] private TweenMotion recovery = new TweenMotion { dur = 0.45f, ease = Ease.OutQuad };
        [SerializeField, Range(0f, 1f)] private float killIntensity = 0.35f;
        [SerializeField] private TweenMotion killFade = new TweenMotion { dur = 0.4f, ease = Ease.OutQuad };

        private Vignette _vignette;
        private Color _originalColor;
        private float _originalIntensity;
        private float _previousHealth;
        private Tween _recoveryTween;
        private Color _healthColor;
        private float _healthIntensity;
        private Color _killColor;
        private float _killWeight;
        private Tween _killTween;

        private void Start()
        {
            if (playerHealth == null || !GetComponent<Volume>().profile.TryGet(out _vignette))
            {
                Debug.LogError("플레이어 HealthCompo와 Volume의 Vignette를 연결해 주세요.", this);
                enabled = false;
                return;
            }

            BindHealth();
        }

        private void OnEnable()
        {
            if (_vignette != null)
                BindHealth();
        }

        private void BindHealth()
        {
            _originalColor = _vignette.color.value;
            _originalIntensity = _vignette.intensity.value;
            _previousHealth = playerHealth.CurrentHealth;
            ApplyHealth(_previousHealth, 0f);
            playerHealth.OnHealthChanged += HandleHealthChanged;
        }

        private void OnDisable()
        {
            if (playerHealth != null)
                playerHealth.OnHealthChanged -= HandleHealthChanged;

            StopRecovery();
            _killTween?.Kill();
            _killWeight = 0f;
            if (_vignette != null)
            {
                _vignette.color.value = _originalColor;
                _vignette.intensity.value = _originalIntensity;
            }
        }

        private void HandleHealthChanged(float health)
        {
            if (Mathf.Approximately(health, _previousHealth))
                return;

            float lostHealth = Mathf.Max(0f, _previousHealth - health);
            _previousHealth = health;
            ApplyHealth(health, lostHealth);
        }

        private void ApplyHealth(float health, float lostHealth)
        {
            float maxHealth = playerHealth.MaxHealth;
            Color tint = vignetteByHealth.Evaluate(maxHealth > 0f ? Mathf.Clamp01(health / maxHealth) : 0f);
            float baseline = tint.a * recoveryInstanceMulti;
            tint.a = 1f;
            _healthColor = tint;

            StopRecovery();
            float boost = maxHealth > 0f ? lostHealth / maxHealth : 0f;
            float divisor = boostDivide > 0f ? boostDivide : 1f;
            _healthIntensity = Mathf.Clamp01(Mathf.Clamp01(baseline + boost) / divisor);
            ApplyVignette();
            if (_healthIntensity > baseline)
            {
                _recoveryTween = DOVirtual.Float(_healthIntensity, baseline, recovery.dur, value =>
                    {
                        _healthIntensity = value;
                        ApplyVignette();
                    })
                    .SetEase(recovery.ease)
                    .SetUpdate(false)
                    .OnComplete(() => _recoveryTween = null);
            }
        }

        public void PlayKillTint(Color color)
        {
            if (!isActiveAndEnabled || _vignette == null)
                return;

            _killTween?.Kill();
            _killColor = color;
            _killWeight = 1f;
            ApplyVignette();
            _killTween = DOVirtual.Float(1f, 0f, killFade.dur, weight =>
                {
                    _killWeight = weight;
                    ApplyVignette();
                })
                .SetEase(killFade.ease)
                .SetUpdate(true)
                .OnKill(() => _killTween = null);
        }

        private void ApplyVignette()
        {
            _vignette.color.value = Color.Lerp(_healthColor, _killColor, _killWeight);
            _vignette.intensity.value = Mathf.Lerp(_healthIntensity, Mathf.Max(_healthIntensity, killIntensity), _killWeight);
        }

        private void StopRecovery()
        {
            _recoveryTween?.Kill();
            _recoveryTween = null;
        }
    }
}
