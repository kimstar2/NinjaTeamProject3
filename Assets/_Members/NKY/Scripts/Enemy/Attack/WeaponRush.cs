using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy.Attack
{
    public class WeaponRush : AbstractWeapon
    {
        [SerializeField] private float rushSpeed;
        [SerializeField] private float rushDuration;
        [SerializeField] private float stunRate;
        [SerializeField] private float rushChargeRate;

        public override void Init()
        {
            base.Init();
            IsAttacking = false;
        }

        public override void Attack(AttackData data)
        {
            if (WeaponOwner.TryGetComponent(out AbstractEnemy agent))
            {
                if(agent.MoveCompo != null)
                    RushAttack(data, agent.MoveCompo);
            }

        }

        private void RushAttack(AttackData data, IVelocityAddable moveable)
        {
            BeginAttack();
            Vector2 dir = data.WorldMousePos - WeaponOwner.transform.position;
            dir.Normalize();
            
            Sequence seq = DOTween.Sequence();

            seq.AppendInterval(rushChargeRate);
            seq.AppendCallback(() =>
                {
                    moveable.SetAddVelocity(dir * rushSpeed);
                });
            seq.AppendInterval(rushDuration);
            seq.AppendCallback(() =>
                {
                    moveable.SetAddVelocity(Vector2.zero);
                });
            seq.AppendInterval(stunRate);
            seq.AppendCallback(() =>
            {
                AttackSuccess();
                EndAttack();
            });
        }
    }
}