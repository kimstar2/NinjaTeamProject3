using System;
using System.Collections.Generic;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.FeedbackSystem;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player.Stats.Combo
{
    public class ComboStatApplier : MonoModule , IAfterInitModule , IDamageData
    {
        [field:SerializeField] public List<BaseApplyStat> BaseApplyStats { get; private set; } = new();
        [SerializeField] private FeedbackPlayer onAttackFeedback;
        private readonly Dictionary<StatType,List<StatModifier>> _appliedStats = new();
        
        public event Action<DamageData> OnDamageData;
        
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
            _weaponHandler.OnAttackSuccess += ApplyCombo;
        }
        
        private void OnDestroy()
        {
            _weaponHandler.OnAttackSuccess -= ApplyCombo;
            ClearModifiers();
        }
        
        public void ApplyCombo()
        {
            foreach (var applyStat in BaseApplyStats)
            {
                if (!_agentStats.TryGetStat(applyStat.statType, out StatUnit stat)) continue;
                
                StatModifier mod = new StatModifier(applyStat.applyValue,applyStat.statModType);
 
                _appliedStats[applyStat.statType].Add(mod);
                stat.AddModifier(mod);
            }
            onAttackFeedback.PlayAllFeedback();
        }     
        public void ApplyCombo(DamageData damageData)
        {
            ApplyCombo();
            OnDamageData?.Invoke(damageData);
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