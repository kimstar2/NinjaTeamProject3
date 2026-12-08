using System;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat
{
    public class HealthTaker : MonoModule
    {
        [SerializeField] private float takeHealthPerSecond;
        [SerializeField] private bool startTaking;
        private HealthCompo _healthCompo;
        
        public bool IsTake { get; private set; }

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _healthCompo = owner.GetModule<HealthCompo>();
            
            IsTake = startTaking;
        }

        private void FixedUpdate()
        {
            if (IsTake)
                Take();
        }

        private void Take()
        {
            _healthCompo.TakeDamage(Time.fixedDeltaTime/takeHealthPerSecond);
            
        }

        public void SetTake(bool take)
        {
            IsTake = take;
        }
    }
}