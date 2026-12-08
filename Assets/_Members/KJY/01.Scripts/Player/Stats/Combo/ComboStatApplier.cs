using System.Collections.Generic;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player.Stats.Combo
{
    public class ComboStatApplier : MonoModule , IAfterInitModule
    {
        [field:SerializeField] public List<BaseApplyStat> BaseApplyStats { get; private set; } = new();
        private readonly Dictionary<StatType,List<StatModifier>> _appliedStats = new();
        
        #region Compo

        private AgentWeaponHandler _weaponHandler;
        private AgentStats _agentStats;
        
        #endregion

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);

            _agentStats = owner.GetModule<AgentStats>();
            _weaponHandler = owner.GetModule<AgentWeaponHandler>();

            foreach (BaseApplyStat applyStat in BaseApplyStats)
                _appliedStats.Add(applyStat.statType, new List<StatModifier>());
        }
        
        public void AfterInit()
        {
            _weaponHandler.OnAttackSuccess += HandleAttackSuccess;
        }
        
        private void OnDestroy()
        {
            _weaponHandler.OnAttackSuccess -= HandleAttackSuccess;
            ClearModifiers();
        }
        
        private void HandleAttackSuccess()
        {
            foreach (var applyStat in BaseApplyStats)
            {
                if (!_agentStats.TryGetStat(applyStat.statType, out StatUnit stat)) continue;
                
                StatModifier mod = new StatModifier(applyStat.applyValue,applyStat.statModType);
 
                _appliedStats[applyStat.statType].Add(mod);
                stat.AddModifier(mod);
            }
        }

        private void ClearModifiers()
        {
            foreach (var pair in _appliedStats)
            {
                pair.Deconstruct(out var type , out var mods);
                if (!_agentStats.TryGetStat(type, out StatUnit stat))
                    continue;
                foreach (StatModifier mod in mods)
                    stat.RemoveModifier(mod);
            }
            _appliedStats.Clear();
        }
        
    }
}