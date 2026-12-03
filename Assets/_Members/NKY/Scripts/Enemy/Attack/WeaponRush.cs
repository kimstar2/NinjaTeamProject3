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
        [SerializeField] private float rushRange;
        [SerializeField] private float stunRate;
        [SerializeField] private float rushChargeRate;
        public override void Attack(AttackData data)
        {
            if (WeaponOwner.TryGetComponent(out IMoveable moveable))
                RushAttack(data, moveable);
        }

        private void RushAttack(AttackData data, IMoveable moveable)
        {
            Debug.Log("1");
            Vector2 dir = data.WorldMousePos - WeaponOwner.transform.position;
            dir.Normalize();
            
            Sequence seq = DOTween.Sequence();

            seq.AppendInterval(rushChargeRate);
            seq.AppendCallback(() =>
                {
                    moveable.SetDirection(dir);
                    moveable.SetMulti(rushSpeed);
                });
            seq.AppendInterval(rushRange / rushSpeed);
            seq.AppendCallback(() =>
                {
                    moveable.SetMulti(0);
                });
            seq.AppendInterval(stunRate);
        }
    }
}