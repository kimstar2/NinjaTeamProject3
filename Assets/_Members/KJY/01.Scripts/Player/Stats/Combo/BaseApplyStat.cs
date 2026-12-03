using System;
using _Members.KJY._01.Scripts.Stat;

namespace _Members.KJY._01.Scripts.Player.Stats.Combo
{
    [Serializable]
    public struct BaseApplyStat
    {
        public StatType statType;
        public StatModType statModType;
        public float applyValue;
    }
}