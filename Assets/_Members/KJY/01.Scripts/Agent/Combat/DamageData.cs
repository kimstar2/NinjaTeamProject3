using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat
{
    public readonly struct DamageData
    {
        public readonly float Damage;
        public readonly Vector2 Direction;
        public readonly IDamageable Target;

        public DamageData(float damage, Vector2 direction , IDamageable target = null)
        {
            Damage = damage;
            Direction = direction;
            Target = target;
        }
    }
}