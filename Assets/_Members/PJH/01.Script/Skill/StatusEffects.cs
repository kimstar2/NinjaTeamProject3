using System;
using System.Collections;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.PJH._01.Script.Skill
{
    public class StatusEffects : MonoModule, IAfterInitModule
    {
        [Header("Speed Stats")]
        private StatUnit _speedStat;
        private StatModifier _slowModifier;
        private Coroutine _slowCoroutine;
        
        private AgentStats stats;
        
        public void AfterInit()
        {
            stats = Owner.GetModule<AgentStats>();
            
            if(stats != null)
                stats.TryGetStat(StatType.Speed, out _speedStat);
        }



        public void ApplySlow(float speedAmount, float slowDuration)
        {
            if (_speedStat == null || slowDuration <= 0f) return;

            ClearSlow();

            float reduction = Mathf.Clamp01(speedAmount);
            _slowModifier = new StatModifier(-reduction, StatModType.PercentMulti);
            _speedStat.AddModifier(_slowModifier);
            
            _slowCoroutine = StartCoroutine(RemoveSlowAfter(slowDuration));
        }

        private IEnumerator RemoveSlowAfter(float duration)
        {
            yield return new WaitForSeconds(duration);
            _slowCoroutine = null;
            ClearSlow();
        } 

        private void ClearSlow()
        {
            if (_slowCoroutine != null)
            {
                StopCoroutine(_slowCoroutine);
                _slowCoroutine = null;
            }

            if (_slowModifier != null)
            {
                _speedStat.RemoveModifier(_slowModifier);
                _slowModifier = null;
            }
        }

        private void OnDisable()
        {
            ClearSlow();
        }
    }
}