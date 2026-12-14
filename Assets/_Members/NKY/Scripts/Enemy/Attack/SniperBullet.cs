using _Members.KJY._01.Scripts.Agent.Combat;
using _TevLib.Extension.Feedbacks;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;
using _TevLib.FeedbackSystem.Feedbacks;
using Unity.Cinemachine;
using Unity.VisualScripting;
using IPoolable = _TevLib.ServiceLocatorSystem.PoolService.IPoolable;

namespace _Members.NKY.Scripts.Enemy.Attack
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class SniperBullet : MonoBehaviour, IPoolable
    {
        [SerializeField] private float lifetime = 3f;
        [SerializeField] private CinemachineImpulseSource impulse;
        [SerializeField] private float impulseForce;
        [field:SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;
        public Rigidbody2D RbCompo {get; private set;}
        private LayerMask _targetLayerMask;
        private int _damage;
        private float _spawnTime;
        [SerializeField] private LayerMask wallLayers;
        [SerializeField] private SoundFeedback impactSound;

        private void Awake()
        {
            RbCompo = GetComponent<Rigidbody2D>();
        }

        private void OnEnable() => _spawnTime = Time.time;

        private void Update()
        {
            if (Time.time - _spawnTime >= lifetime)
                InPool();
        }

        public void EnterImpulse(Vector2 dir)
        {
            impulse.GenerateImpulseWithVelocity(dir * impulseForce);
        }
        public void SetBullet(LayerMask targetLayerMask, int damage)
        {
            _targetLayerMask = targetLayerMask;
            _damage = damage;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!isActiveAndEnabled) return;
            int layer = 1 << other.gameObject.layer;
            if ((wallLayers.value & layer) == 0)
            {
                if ((_targetLayerMask.value & layer) == 0 || !other.TryGetComponent<IDamageable>(out var target))
                    return;
                Vector2 direction = (other.transform.position - transform.position).normalized;
                target.ApplyDamage(new DamageData(_damage, direction, target));
            }

            if (impactSound != null) impactSound.PlayFeedback();
            InPool();
        }

        private void InPool()
        {
            RbCompo.linearVelocity = Vector2.zero;
            ServiceLocator.GetService<IPoolingService>().Push(this);
        }
        
        public void ResetItem()
        {
            
        }
    }
}