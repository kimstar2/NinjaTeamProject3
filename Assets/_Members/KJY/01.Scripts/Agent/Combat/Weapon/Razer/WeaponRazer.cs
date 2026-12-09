using System;
using _Members.KJY._01.Scripts.Player;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon.Razer
{
    public class WeaponRazer : AbstractWeapon
    {
        [SerializeField] private float maxChargingTime = 3f;
        [SerializeField] private float minChargingTime = 0.5f;
        
        [Header("Event Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private UnityEvent onStartCharging;
        [SerializeField] private UnityEvent<Vector2,float> onFire;
        private PlayerController _playerController;
        private IVelocityAddable _velocityAdder;
        private bool _onCharging;

        public override void Init()
        {
            base.Init();
            _playerController = WeaponOwner.GetComponent<PlayerController>();
            _velocityAdder = WeaponOwner.GetModule<IVelocityAddable>();
        }

        public override void Attack(AttackData data)
        {
            if (data.IsAttacking)
            {
                BeginAttack();
                OnCharging();
            }
            else
            {
                EndAttack();
                StopCharging();
            }
        }

        private void OnCharging()
        {
            _onCharging = true;
            onStartCharging?.Invoke();
            
            AsyncCharging().Forget();
        }

        private async UniTaskVoid AsyncCharging()
        {
            float cumulativeTime = 0f;
            while (_onCharging)
            {
                cumulativeTime += Time.deltaTime;
                Debug.Log(cumulativeTime);
                if (cumulativeTime > maxChargingTime)
                    return;
                await UniTask.Yield();
            }
            if (cumulativeTime < minChargingTime)
                return;
            
            Fire(cumulativeTime);
        }

        private void Fire(float cumulativeTime)
        {
            Vector2 dir = (_playerController.WorldMousePosition() - (Vector2)_playerController.transform.position).normalized;
            // _velocityAdder.SetAddVelocity();
            onFire?.Invoke(dir,cumulativeTime);
        }

        private void StopCharging()
        {
            _onCharging = false;
        }
    }
}