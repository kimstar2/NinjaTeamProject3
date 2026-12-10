using System;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon
{
    public class LifeStealer : MonoModule , IAfterInitModule
    {
        private HealthCompo _healthCompo;
        private AgentStats _agentStats;
        private StatUnit _lifeStealStat;
        private ComboStatApplier _comboStatApplier;

        private bool _canLifeSteal;

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _healthCompo = owner.GetModule<HealthCompo>();
            _agentStats = owner.GetModule<AgentStats>();
            _comboStatApplier = owner.GetModule<ComboStatApplier>();
        }

        public void AfterInit()
        {
            _comboStatApplier.OnDamageData += LifeSteal;
        }

        private void OnDestroy()
        {
            _comboStatApplier.OnDamageData -= LifeSteal;
        }
        
        private void Start()
        {
            _canLifeSteal = _agentStats.TryGetStat(StatType.LifeSteal, out _lifeStealStat);
        }


        public void LifeSteal(DamageData data)
        {
            if (!_canLifeSteal) return;
            _healthCompo.TakeHeal(data.Damage * _lifeStealStat.Value);
        }
    }
}