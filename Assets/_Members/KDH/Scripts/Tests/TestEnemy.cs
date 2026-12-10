using _Members.KJY._01.Scripts.Agent.Combat;
using System;
using _Members.KJY._01.Scripts.Agent;
using UnityEngine;

namespace _Members.KDH.Scripts
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class TestEnemy : AbstractAgent
    {
        [SerializeField] private float health = 100f;
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private float detectRange;
        [SerializeField] private float speed;

        public AbstractAgent Owner { get; protected set; }
        public event Action<DamageData> OnDamage;
        public event Action<DamageData> OnDead;

        private Rigidbody2D _rbCompo;

        // private void Awake()
        // {
            // _rbCompo = GetComponent<Rigidbody2D>();
        // }

        private void FixedUpdate()
        {
            if (FindTarget() != null && !IsDead)
            {
                Vector2 direction = FindTarget().transform.position - transform.position;

                _rbCompo.linearVelocity = direction.normalized * speed;
            }
            else
            {
                _rbCompo.linearVelocity = Vector2.zero;
            }
        }

        private Collider2D FindTarget()
        {
            return Physics2D.OverlapCircle(transform.position, detectRange, targetLayer);
        }

        public void ApplyDamage(DamageData damageData)
        {
            if (IsDead)
            {
                return;
            }

            health -= damageData.Damage;
            OnDamage?.Invoke(damageData);
   
            if (health <= 0)
            {
                OnDead?.Invoke(damageData);
                Destroy(gameObject);
            }
        }
    }
}
