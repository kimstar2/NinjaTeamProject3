using System;
using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ModuleSystem;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy.Attack
{
    public class WeaponRush : AbstractWeapon
    {
        [Header("skill settings")] 
        [SerializeField] private Ease dashEase;
        [SerializeField] private float rushChargeRate;
        [SerializeField] private float rushForce;
        [SerializeField] private float rushDuration;
        [SerializeField] private float stunRate;
        
        private CircleOverlap overlap;
        private readonly HashSet<Collider2D> _hits = new HashSet<Collider2D>();
        
        private CancellationTokenSource _cts;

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
                    RushAttack(data, agent.MoveCompo).Forget();
                }
            }

        }

        private async UniTask RushAttack(AttackData data, IVelocityAddable velocityAdder)
        {
            BeginAttack();
            Vector2 dir = data.WorldMousePos - WeaponOwner.transform.position;
            dir.Normalize();

            _cts = new CancellationTokenSource();
            
            await UniTask.WaitForSeconds(rushChargeRate);
            
            HitCheckLoop(_cts.Token).Forget();
            
            await AsyncDash(_cts.Token, velocityAdder, dir);
            
            _cts.KillToken();
            
            await UniTask.WaitForSeconds(stunRate);
            

            EndAttack();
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
                await dashTween.ToUniTask(cancellationToken: token);
            }
            catch (OperationCanceledException) { }
            finally
            {
                velocityAdder.SetAddVelocity(targetDir * applyValue);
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