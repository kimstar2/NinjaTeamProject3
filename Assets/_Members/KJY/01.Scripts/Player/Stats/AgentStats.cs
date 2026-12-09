using System;
using System.Collections.Generic;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.ModuleSystem;
using NaughtyAttributes;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player.Stats
{
    public class AgentStats : MonoModule
    {
        [field:SerializeField] public List<AgentStat> BaseStats { get; private set; } = new();
        private readonly Dictionary<StatType, StatUnit> _statDict = new();

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            foreach (AgentStat agentStat in BaseStats)
            {
                Add(agentStat.statType, agentStat.stat);
            }
        }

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