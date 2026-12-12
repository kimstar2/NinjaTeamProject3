using System;
using System.Collections;
using System.Threading;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ModuleSystem;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.PJH._01.Script.Skill
{
    public class StatusEffects : MonoModule, IAfterInitModule
    {
        [Header("Speed Stats")]
        private StatUnit _speedStat;
        private StatModifier _slowModifier;
        private CancellationTokenSource _cts;
        
        [Header("Stun Stats")]
        private float _stunUntil;

        public bool IsStunned { get; private set; }
        private CancellationTokenSource _stunCts;
        
        private AgentStats stats;
        
        public void AfterInit()
        {
            stats = Owner.GetModule<AgentStats>();
            
            if(stats != null)
                stats.TryGetStat(StatType.Speed, out _speedStat);
        }



        public void ApplyStun(float duration)
        {
            ClearStun();

            _stunCts = new CancellationTokenSource();
            IsStunned = true;
            
            RemoveStunAfter(duration, _stunCts.Token).Forget();
        }



        public void ApplySlow(float slowAmount, float slowDuration)
        {
            if (_speedStat == null || slowDuration <= 0f) return;

            ClearSlow();

            float reduction = Mathf.Clamp01(slowAmount);
            _slowModifier = new StatModifier(-reduction, StatModType.PercentMulti);
            _speedStat.AddModifier(_slowModifier);
            
            _cts = new CancellationTokenSource();

            RemoveSlowAfter(slowDuration,_cts.Token).Forget();
        }

        private async UniTask RemoveStunAfter(float duration, CancellationToken ct)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: ct);

            if (!ct.IsCancellationRequested)
                ClearStun();
        }

        

        private async UniTask RemoveSlowAfter(float duration, CancellationToken ct)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: ct);
            
            if(!ct.IsCancellationRequested)
                ClearSlow();
        } 
        
        private void ClearStun()
        {
            var previousTokenSource = _stunCts;

            _stunCts = null;
            IsStunned = false;
            previousTokenSource?.KillToken();
        }

        private void ClearSlow()
        {
            var previousTokenSource = _cts;
            
            _cts = null;
            
            previousTokenSource?.KillToken();

            if (_slowModifier != null)
            {
                _speedStat.RemoveModifier(_slowModifier);
                _slowModifier = null;
            }
        }

        private void OnDisable()
        {
            ClearSlow();
            ClearStun();
        }
    }
}