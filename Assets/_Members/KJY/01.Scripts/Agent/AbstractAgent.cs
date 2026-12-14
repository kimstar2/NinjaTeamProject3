using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent
{
    public abstract class AbstractAgent : ModuleOwner , IAfterInitModule
    {
        public HealthCompo HealthCompo { get; private set; }
        public Hitbox HitBox { get; private set; }
        public AgentRenderer AgentRenderer { get; private set; }
        public bool IsDead { get; protected set; }
        public Vector2 FacingDirection { get; protected set; }

        protected override void InitializeModules()
        {
            base.InitializeModules();
            HealthCompo = GetModule<HealthCompo>();
            HitBox = GetModule<Hitbox>();
            AgentRenderer = GetModule<AgentRenderer>();
        }
        
        public void AfterInit()
        {
            HealthCompo.Init();
        }
        
        protected override void AfterInitializeModules()
        {
            base.AfterInitializeModules();
            HitBox.OnDamage += HandleDamageApplied;
            HealthCompo.OnDead += HandleDead;
        }

        protected virtual void OnDestroy()
        {
            HitBox.OnDamage -= HandleDamageApplied;
            HealthCompo.OnDead -= HandleDead;
        }

        protected virtual void HandleDead()
        {
            IsDead = true;
        }
        
        protected virtual void HandleDamageApplied(DamageData dmgData)
        {
            HealthCompo.TakeDamage(dmgData);
        }
    }
}
