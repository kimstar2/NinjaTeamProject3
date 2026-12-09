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
                if (agent.MoveCompo != null)
                {
                    RushAttack(data, agent.MoveCompo).Forget();
                }
            }

        }

        private async UniTask RushAttack(AttackData data, IVelocityAddable moveable)
        {
            BeginAttack();
            Vector2 dir = data.WorldMousePos - WeaponOwner.transform.position;
            dir.Normalize();

            await UniTask.WaitForSeconds(rushChargeRate);
            moveable.SetAddVelocity(dir * rushSpeed);
            await UniTask.WaitForSeconds(rushDuration);
            moveable.SetAddVelocity(Vector2.zero);
            await UniTask.WaitForSeconds(stunRate);

            AttackSuccess();
            EndAttack();
        }
    }
}