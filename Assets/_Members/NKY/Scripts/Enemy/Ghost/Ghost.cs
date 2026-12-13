using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Player.Stats;
using _TevLib.Extension.Particle;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy.Ghost
{
    public class Ghost : AbstractAgent, IPoolable
    {
        [field:SerializeField] public PoolItemSO Item { get; private set; }
        [SerializeField] private PoolItemSO effectItem;
        public GameObject GameObject => gameObject;
        
        public EnemyDataSo Data {get; private set;}
        public AgentStats StatsCompo { get; private set; }
        private SpriteRenderer _sr;

        public override void Awake()
        {
            base.Awake();
            _sr = GetComponentInChildren<SpriteRenderer>();
        }

        protected override void InitializeModules()
        {
            base.InitializeModules();
            StatsCompo = GetModule<AgentStats>();
        }

        public void SetData(EnemyDataSo data)
        {
            Data = data;
            StatsCompo.TryGetStat(StatType.Health, out var health);
            health.baseValue = 1;
            _sr.sprite = data.enemySprite;
        }

        protected override void HandleDead()
        {
            base.HandleDead();
            
            if(!ServiceLocator.GetService<IPoolingService>().Pop(effectItem).GameObject.
               TryGetComponent(out ParticlePlayer effect))
                return;
            effect.SetPositionAndPlay(transform.position);

            ServiceLocator.GetService<IPoolingService>().Push(this);
        }

        protected override void HandleDamageApplied(DamageData dmgData)
        {
            if(dmgData.IsGetGhost)
                base.HandleDamageApplied(dmgData);
        }

        public void ResetItem()
        {
            
        }
    }
}