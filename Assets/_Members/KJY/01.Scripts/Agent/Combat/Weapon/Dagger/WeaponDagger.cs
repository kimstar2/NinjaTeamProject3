using _Members.KJY._01.Scripts.Object.Detector;
using _Members.NKY.Scripts.Enemy.Ghost;
using _TevLib.ModuleSystem;
using DG.Tweening;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon.Dagger
{
    public class WeaponDagger : AbstractWeapon
    {
        [SerializeField] private Transform daggerPivot;
        [SerializeField] private CircleOverlap attackOverlap;

        [Header("Dagger Setting")]
        [SerializeField] private float duration;
        [SerializeField] private Ease ease;
        [SerializeField] private float swingAngle;       
        
        [Header("Dagger Setting")]
        [SerializeField] private float dashForce;
        [SerializeField] private float dashDur;
        [SerializeField] private Ease dashEase;
        
        
        private Tween _daggerTween; 
        private Tween _dashTween; 
        
        
        private int _currentDir = 1;

        public override void Attack(AttackData data)
        {
            if (!data.IsAttacking) return;
            
            BeginAttack();
            PlayAttackFeedback();
            
            IsAttacking = true;
            CanChange = false;
            
            AttackTween();
            float damage = AttackPower;
            attackOverlap.Detect();
            for (int i = 0; i < attackOverlap.Count; i++)
            {
                if (!attackOverlap.Result[i].TryGetComponent(out IDamageable damageable)) continue;
                if (damageable.OwnerAgent is Ghost)
                    continue;
                
                DamageData = new DamageData(damage, data.WorldMousePos, damageable);
                damageable.ApplyDamage(DamageData);
                AttackSuccess();
            }
        }
        

        private void AttackTween()
        {
            _daggerTween?.Kill();
            _daggerTween = daggerPivot.
                DOLocalRotate(Vector3.forward * (swingAngle * _currentDir), duration).
                SetEase(ease).
                OnComplete(() =>
                {
                    CanChange = true;
                    IsAttacking = false;
                    EndAttack();
                });
            _currentDir *= -1;
        }
    }
}
