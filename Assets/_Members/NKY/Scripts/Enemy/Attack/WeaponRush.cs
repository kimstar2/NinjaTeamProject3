using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using Cysharp.Threading.Tasks;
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
            if(WeaponOwner.TryGetComponent(out IMoveable moveable))
            AsyncAttack(data, moveable);
        }

        private async UniTask AsyncAttack(AttackData data, IMoveable moveable)
        {
            Vector2 dir = data.WorldMousePos - WeaponOwner.transform.position;
            dir.Normalize();
            
            await UniTask.WaitForSeconds(rushChargeRate);
            
            moveable.SetDirection(dir);
            moveable.SetMulti(rushSpeed);
            
            await UniTask.WaitForSeconds(rushRange / rushSpeed);
            
            moveable.SetMulti(0);
            
            await UniTask.WaitForSeconds(stunRate);
        }
    }
}