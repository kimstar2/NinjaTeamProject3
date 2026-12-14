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
        
        [SerializeField] private float lifeTime = 5f;

        private float _timer;
        private bool _isReturned;
        public GameObject GameObject => gameObject;
        
        public EnemyDataSo Data {get; private set;}
        public AgentStats StatsCompo { get; private set; }
        private SpriteRenderer _sr;
        [SerializeField] private ParticleSystem mist;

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

        public void SetData(EnemyDataSo data, SpriteRenderer source)
        {
            Data = data;
            StatsCompo.TryGetStat(StatType.Health, out var health);
            health.baseValue = 1;
            transform.position = source.transform.position;
            _sr.sprite = source.sprite;
            _sr.flipX = source.flipX;
            _sr.flipY = source.flipY;
            _sr.transform.rotation = source.transform.rotation;
            _sr.transform.localScale = source.transform.lossyScale;
            if (mist != null)
            {
                var shape = mist.shape;
                shape.scale = new Vector3(_sr.bounds.extents.x, _sr.bounds.extents.y, 1f);
                mist.Clear();
                mist.Play();
            }
            
            _timer = 0f;
            _isReturned = false;
        }
        
        private void Update()
        {
            if (_isReturned) return;

            _timer += Time.deltaTime;
            if (_timer >= lifeTime)
                ReturnToPool();
        }

        protected override void HandleDead()
        {
            base.HandleDead();
            
            if (effectItem != null && ServiceLocator.GetService<IPoolingService>().Pop(effectItem) is ParticlePlayer effect)
                effect.SetPositionAndPlay(transform.position);
            
            ReturnToPool();
        }
        
        private void ReturnToPool()
        {
            if (_isReturned) return;
            _isReturned = true;
            ServiceLocator.GetService<IPoolingService>().Push(this);
        }

        protected override void HandleDamageApplied(DamageData dmgData)
        {
            if(dmgData.IsGetGhost)
                base.HandleDamageApplied(dmgData);
        }

        public void ResetItem()
        {
            IsDead = false;
            Data = null;
            _isReturned = false;
            _timer = 0f;
        }
    }
}
