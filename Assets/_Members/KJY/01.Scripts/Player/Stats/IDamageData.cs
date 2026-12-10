using System;
using _Members.KJY._01.Scripts.Agent.Combat;

namespace _Members.KJY._01.Scripts.Player.Stats
{
    public interface IDamageData
    {
        event Action<DamageData> OnDamageData;
    }
}