using _Members.KJY._01.Scripts.Agent.Combat;
using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Members.KJY._01.Scripts.Utils.Cam
{
    [RequireComponent(typeof(Volume))]
    public class PlayerHealthSaturation : MonoBehaviour
    {
        [SerializeField] private HealthCompo playerHealth;
        [SerializeField,MinMaxSlider(-100,100)] private Vector2Int saturationRange;

        private ColorAdjustments _colorAdjustments;
        private float _originalSaturation;

        private void Start()
        {
            if (playerHealth == null || !GetComponent<Volume>().profile.TryGet(out _colorAdjustments))
            {
                Debug.LogError("플레이어 HealthCompo와 Volume의 Color Adjustments를 연결해 주세요.", this);
                enabled = false;
                return;
            }

            BindHealth();
        }

        private void OnEnable()
        {
            if (_colorAdjustments != null)
                BindHealth();
        }

        private void BindHealth()
        {
            _originalSaturation = _colorAdjustments.saturation.value;
            playerHealth.OnHealthChanged += ApplySaturation;
            ApplySaturation(playerHealth.CurrentHealth);
        }

        private void ApplySaturation(float health)
        {
            float maxHealth = playerHealth.MaxHealth;
            float healthRatio = maxHealth > 0f ? health / maxHealth : 0f;
            _colorAdjustments.saturation.value = Mathf.Lerp(saturationRange.x, saturationRange.y, healthRatio);
        }

        private void OnDisable()
        {
            if (playerHealth != null)
                playerHealth.OnHealthChanged -= ApplySaturation;

            if (_colorAdjustments != null)
                _colorAdjustments.saturation.value = _originalSaturation;
        }
    }
}
