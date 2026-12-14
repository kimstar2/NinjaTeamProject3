using System;
using System.Threading;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy.Attack
{
    public class WeaponSniper : AbstractWeapon, IAsyncWeapon
    {
        [Header("skill settings")]
        [SerializeField] private float waitDuration;
        [SerializeField] private float chargeRate;

        [Header("fire settings")]
        [SerializeField] private Transform firePoint;
        [SerializeField] private PoolItemSO bulletPrefab;
        [SerializeField] private float bulletSpeed = 30f;

        [Header("detect settings")]
        [SerializeField] private float detectRadius = 10f;
        [SerializeField] private int damage;
        [SerializeField] private LayerMask targetLayer;

        private Transform _target;

        public CancellationTokenSource Cts { get; private set; }

        public override void Init()
        {
            base.Init();
            IsAttacking = false;
        }

        private void OnDisable() => CancelToken();

        public override void Attack(AttackData data)
        {
            if (WeaponOwner.TryGetComponent(out AbstractEnemy agent))
            {
                if (agent.MoveCompo != null)
                {
                    AsyncAttack(data, agent.MoveCompo).Forget();
                }
            }
        }

        public async UniTask AsyncAttack(AttackData data, IVelocityAddable velocityAdder)
        {
            if (IsAttacking) return;

            IsAttacking = true;
            BeginAttack();
            Cts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            CancellationToken token = Cts.Token;

            try
            {
                // 시작할 때 한 번만 탐색, 없으면 종료 (finally에서 EndAttack 발행)
                Collider2D hit = Physics2D.OverlapCircle(transform.position, detectRadius, targetLayer);
                if (hit == null) return;
                _target = hit.transform;

                // 1. 대기하면서 계속 조준
                Vector2 direction = GetTargetDirection();
                Aim(direction);
                float timer = 0f;

                while (timer < waitDuration)
                {
                    await UniTask.Yield(PlayerLoopTiming.Update, token);
                    timer += Time.deltaTime;

                    if (_target == null) return; // 조준 중 타겟이 파괴된 경우

                    direction = GetTargetDirection();
                    Aim(direction);
                }

                // 2. 방향 고정 후 차징
                await UniTask.Delay(TimeSpan.FromSeconds(chargeRate), cancellationToken: token);

                // 3. 발사
                PlayAttackFeedback();
                Fire(direction);
            }
            catch (OperationCanceledException)
            {
            }
            finally
            {
                IsAttacking = false;
                _target = null;
                Cts.Dispose();
                Cts = null;
                EndAttack(); // 정상 / 취소 / 타겟 없음 / 타겟 소실 모두 여기로 모임
            }
        }

        private Vector2 GetTargetDirection()
        {
            return ((Vector2)(_target.position - transform.position)).normalized;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, detectRadius);
        }

        private void Aim(Vector2 direction)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void Fire(Vector2 direction)
        {
            IPoolingService pool = ServiceLocator.GetService<IPoolingService>();
            SniperBullet bullet = pool.Pop(bulletPrefab) as SniperBullet;
            
            if(bullet == null) return;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = rotation;
            bullet.SetBullet(targetLayer, damage);
            bullet.RbCompo.linearVelocity = direction * bulletSpeed;
            bullet.EnterImpulse(direction);
        }

        public void CancelToken()
        {
            if (!IsAttacking) return;

            try
            {
                Cts?.Cancel();
            }
            catch (ObjectDisposedException)
            {
            }
        }
    }
}