using System;
using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Utils;
using _Members.NKY.Scripts.Interface;
using _TevLib.ModuleSystem;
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
            BeginAttack();
            Vector2 dir = data.WorldMousePos - WeaponOwner.transform.position;
            dir.Normalize();

            Cts = new CancellationTokenSource();
            IsAttacking = true;
            await UniTask.WaitForSeconds(rushChargeRate);
            
            HitCheckLoop(Cts.Token).Forget();
            
            await AsyncDash(Cts.Token, velocityAdder, dir);
            
            Cts.KillToken();
            
            await UniTask.WaitForSeconds(stunRate);
            IsAttacking = false;

            EndAttack();
        }

        public void CancelToken()
        {
            if(!IsAttacking) return;
            
            try
            {
                Cts?.Cancel();
            }
            catch (ObjectDisposedException)
            {
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        public async UniTask AsyncDash(CancellationToken token, IVelocityAddable velocityAdder,Vector2 targetDir)
        {
            float applyValue = rushForce;
            velocityAdder.SetAddVelocity(targetDir * applyValue);

            try
            {
                Tween dashTween = DOTween.To(() => applyValue, x =>
                {
                    applyValue = x;
                    velocityAdder.SetAddVelocity(targetDir * applyValue);
                }, 0f, rushDuration).SetEase(dashEase);
                await dashTween.ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, cancellationToken: token);
                velocityAdder.SetAddVelocity(Vector2.zero);
            }
            catch (OperationCanceledException)
            {
                velocityAdder.SetAddVelocity(Vector2.zero);
                throw;
            }
            finally
            {
                IsAttacking = false;
                EndAttack();
            }
        }

        private async UniTask HitCheckLoop(CancellationToken token)
        {
            _hits.Clear();
            while (token.IsCancellationRequested == false)
            {
                await UniTask.Delay(20, cancellationToken: token);
                overlap.Detect();
                if(overlap.Count <= 0)
                    continue;

                for (int i = 0; i < overlap.Count; ++i)
                {
                    if(!_hits.Add(overlap.Result[i]))
                        continue;
                    if (overlap.Result[i].TryGetComponent(out IDamageable damageable))
                    {
                        DamageData = new DamageData(5f, overlap.Result[i].transform.position, damageable);
                        damageable.ApplyDamage(DamageData);
                        AttackSuccess();
                    }
                }
            }
        }
    }
}