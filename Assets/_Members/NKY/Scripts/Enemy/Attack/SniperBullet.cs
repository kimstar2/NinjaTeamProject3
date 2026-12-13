using _Members.KJY._01.Scripts.Agent.Combat;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy.Attack
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class SniperBullet : MonoBehaviour, IPoolable
    {
        [SerializeField] private float lifetime = 3f;
        [field:SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;
        public Rigidbody2D RbCompo {get; private set;}
        private LayerMask _targetLayerMask;
        private int _damage;
        private float _spawnTime;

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

        public void SetBullet(LayerMask targetLayerMask, int damage)
        {
            _targetLayerMask = targetLayerMask;
            _damage = damage;
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log("1");
            if (other.TryGetComponent(out IDamageable damageable))
            {
                if ((_targetLayerMask.value & 1 << other.gameObject.layer) != 0)
                {
                    Vector2 direction = (other.transform.position - transform.position).normalized;
                    damageable.ApplyDamage(new DamageData(_damage, direction, damageable));
                    InPool();
                }
            }
        }

        private void InPool()
        {
            ServiceLocator.GetService<IPoolingService>().Push(this);
        }
        
        public void ResetItem()
        {
            
        }
    }
}