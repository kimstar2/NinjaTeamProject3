using System;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat
{
    public interface IDamageable
    {
        public AbstractAgent OwnerAgent { get; }
        event Action<DamageData> OnDamage;
        void ApplyDamage(DamageData damageData);
    }
}