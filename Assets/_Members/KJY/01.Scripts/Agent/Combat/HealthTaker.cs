using System;
using System.Threading;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ModuleSystem;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat
{
    public class HealthTaker : MonoModule
    {
        [SerializeField] private float takeDamage;
        [SerializeField] private float takeInterval;
        [SerializeField] private bool startTaking;
        private HealthCompo _healthCompo;
        private CancellationTokenSource _cts;
        
        public bool IsTake { get; private set; }

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _healthCompo = owner.GetModule<HealthCompo>();
            
            IsTake = startTaking;

            if (startTaking)
            {
                _cts = new CancellationTokenSource();
                HealthTakeAsync(_cts.Token).Forget();
            }
        }

        private async UniTask HealthTakeAsync(CancellationToken token)
        { 
            while (IsTake)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(takeInterval), cancellationToken: token);
                Take();
            }
        }


        private void Take()
        {
            _healthCompo.TakeDamage(takeDamage);
            
        }

        public void StartTaking()
        {
            IsTake = true;
        }
        public void StopTaking()
        {
            _cts?.KillToken();
            _cts = null;
            IsTake = false;
        }

        private void OnDestroy()
        {
            StopTaking();
        }
    }
}
