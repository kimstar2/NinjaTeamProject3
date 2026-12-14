using System;
using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Utils;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy.Attack
{
    public class WeaponRush : AbstractWeapon, IAsyncWeapon
    {
        [Header("skill settings")] 
        [SerializeField] private Ease dashEase;
        [SerializeField] private float rushChargeRate;
        [SerializeField] private float rushForce;
        [SerializeField] private float rushDuration;
        [SerializeField] private float rushAcceleration = 240f;
        [SerializeField] private float stunRate;
        
        private CircleOverlap overlap;
        private readonly HashSet<Collider2D> _hits = new HashSet<Collider2D>();
        
        public CancellationTokenSource Cts { get; private set; }

        public override void Init()
        {
            base.Init();
            IsAttacking = false;
            overlap = WeaponOwner.GetComponentInChildren<CircleOverlap>();
        }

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
            if (IsAttacking || velocityAdder is not AstarMovementModule mover) return;

            Vector2 direction = (data.WorldMousePos - WeaponOwner.transform.position).normalized;
            using var source = new CancellationTokenSource();
            Cts = source;
            IsAttacking = true;
            try
            {
                BeginAttack();
                await UniTask.WaitForSeconds(rushChargeRate, cancellationToken: source.Token);
                mover.BeginRush(rushAcceleration);
                PlayAttackFeedback();
                _hits.Clear();
                var motion = new TweenMotion { dur = rushDuration, ease = dashEase };
                int steps = Mathf.Max(1, Mathf.RoundToInt(motion.dur / Time.fixedDeltaTime));
                for (int step = 0; step < steps; step++)
                {
                    float speed = DOVirtual.EasedValue(rushForce, 0f, (float)step / steps, motion.ease);
                    mover.SetRushVelocity(direction * speed);
                    await UniTask.Yield(PlayerLoopTiming.LastFixedUpdate, source.Token);
                    CheckHits();
                }
                mover.EndRush();
                await UniTask.WaitForSeconds(stunRate, cancellationToken: source.Token);
            }
            catch (OperationCanceledException) when (source.IsCancellationRequested) { }
            finally
            {
                if (mover != null) mover.EndRush();
                Cts = null;
                IsAttacking = false;
                EndAttack();
            }
        }

        public void CancelToken() => Cts?.Cancel();

        private void OnDisable() => CancelToken();

        private void CheckHits()
        {
            overlap.Detect();
            for (int i = 0; i < overlap.Count; i++)
            {
                var hit = overlap.Result[i];
                if (!_hits.Add(hit) || !hit.TryGetComponent<IDamageable>(out var damageable))
                    continue;

                DamageData = new DamageData(5f, hit.transform.position, damageable);
                damageable.ApplyDamage(DamageData);
                AttackSuccess();
            }
        }
    }
}
