using System.Collections.Generic;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.ModuleSystem;
using NaughtyAttributes;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player.Stats
{
    public class PlayerStats : MonoModule
    {
        private readonly Dictionary<StatType, StatUnit> _statDict = new();
        
        #region Helper

        public float GetStatOrDefault(StatType type, float baseValue = 0f)
        {
            return TryGetStat(type, out var unit) ? unit.Value : baseValue;
        }
        
        public bool TryGetStat(StatType statType, out StatUnit statUnit)
            => _statDict.TryGetValue(statType, out statUnit);

        public void Add(StatType statType, StatUnit statUnit)
        {
            _statDict.Add(statType, statUnit);
        }
        
        #endregion
    }
}