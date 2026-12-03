using System.Collections.Generic;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player.Stats.Combo
{
    public class ComboStatApplier : MonoModule , IAfterInitModule
    {
        [field:SerializeField] public List<ComboStat> ComboStats { get; private set; } = new();
        [field:SerializeField] public List<BaseApplyStat> BaseApplyStats { get; private set; } = new();
        private readonly Dictionary<StatUnit,List<StatModifier>> _appliedStats = new();
        
        #region Compo

        private AgentWeaponHandler _weaponHandler;
        private PlayerStats _playerStats;
        
        #endregion

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);

            _playerStats = owner.GetModule<PlayerStats>();
            _weaponHandler = owner.GetModule<AgentWeaponHandler>();

            foreach (ComboStat comboStat in ComboStats)
            {
                _playerStats.Add(comboStat.statType, comboStat.stat);
                _appliedStats.Add(comboStat.stat, new List<StatModifier>());
            }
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
                if (!_playerStats.TryGetStat(applyStat.statType, out StatUnit stat)) continue;
                
                StatModifier mod = new StatModifier(applyStat.applyValue,applyStat.statModType);
 
                _appliedStats[stat].Add(mod);
                stat.AddModifier(mod);
            }
        }

        private void ClearModifiers()
        {
            foreach (var pair in _appliedStats)
            {
                foreach (var mod in pair.Value)
                    pair.Key.RemoveModifier(mod);
            }
            _appliedStats.Clear();
        }
        
    }
}