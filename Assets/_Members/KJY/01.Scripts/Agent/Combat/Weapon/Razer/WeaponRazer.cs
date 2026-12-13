using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon.Razer
{
    public class WeaponRazer : AbstractWeapon
    {
        [SerializeField] private RazerAttack razerAttack;
        [SerializeField, Min(0f)] private float maxChargingTime = 3f;
        [SerializeField, Min(0f)] private float minChargingTime = 0.5f;
        [SerializeField] private SpriteRenderer chargeIndicator;
        [SerializeField] private Color chargedColor = new Color(0.25f, 0.9f, 1f);
        [SerializeField] private UnityEvent onStartCharging;
        [SerializeField] private UnityEvent onStopCharging;

        private bool _isCharging;
        private float _chargeStartTime;
        private Color _idleColor;

        private float ChargeDuration => Time.time - _chargeStartTime;
        private float ChargeFraction => ChargeDuration >= maxChargingTime
            ? 1f
            : Mathf.InverseLerp(minChargingTime, maxChargingTime, ChargeDuration);

        private void Update()
        {
            if (_isCharging)
                chargeIndicator.color = Color.Lerp(_idleColor, chargedColor, ChargeFraction);
        }

        public override void Attack(AttackData data)
        {
            if (data.IsAttacking)
            {
                if (_isCharging) return;
                
                _isCharging = true;
                _chargeStartTime = Time.time;
                _idleColor = chargeIndicator.color;
                BeginAttack();
                onStartCharging?.Invoke();
                return;
            }

            if (!_isCharging) return;

            bool ready = ChargeDuration >= minChargingTime;
            float charge = ChargeFraction;
            StopCharging();
            
            if (!ready) return;

            PlayAttackFeedback();
            if (razerAttack.Fire(data.WorldMousePos, charge, AttackPower, WeaponOwner.transform, out DamageData))
                AttackSuccess();
        }

        private void OnDisable()
        {
            if (_isCharging)
                StopCharging();
        }

        private void StopCharging()
        {
            _isCharging = false;
            chargeIndicator.color = _idleColor;
            onStopCharging?.Invoke();
            EndAttack();
        }
    }
}
