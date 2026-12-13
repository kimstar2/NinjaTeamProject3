using System.Collections.Generic;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Utils;
using _Members.NKY.Scripts.Enemy.Ghost;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon.Razer
{
    public class RazerAttack : MonoBehaviour
    {
        [SerializeField] private Transform startAttackPosition;
        [SerializeField] private PoolItemSO beamItem;
        [SerializeField, Min(0f)] private float scale;
        [SerializeField] private BoxOverlap attackOverlap;
        [SerializeField] private LayerMask wallLayers;
        [SerializeField] private Vector2 damageMultiplierRange = new Vector2(0.4f, 1.2f);
        [SerializeField] private Vector2 widthRange = new Vector2(0.12f, 0.5f);

        [Header("Feedback")]
        [SerializeField] private TweenMotion fadeMotion = new TweenMotion { dur = 0.18f, ease = Ease.OutQuad };
        [SerializeField] private CinemachineImpulseSource impulseSource;
        [SerializeField] private float impulseForce;

        private readonly List<RaycastHit2D> _wallHits = new List<RaycastHit2D>();
        private readonly HashSet<IDamageable> _damaged = new HashSet<IDamageable>();

        public bool Fire(Vector2 aimPosition, float charge, float attackPower, Transform owner, out DamageData damageData)
        {
            Vector2 origin = startAttackPosition.position;
            Vector2 direction = (aimPosition - origin).normalized;

            float width = Mathf.Lerp(widthRange.x, widthRange.y, charge);
            float distance = GetBeamDistance(origin, direction, width, owner);
            Vector2 end = origin + direction * distance;
            
            float damage = attackPower * Mathf.Lerp(damageMultiplierRange.x, damageMultiplierRange.y, charge);
            damageData = new DamageData(damage, direction);
            
            _damaged.Clear();
            if (distance > 0f)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                attackOverlap.SetWorldBox((origin + end) * 0.5f, new Vector2(distance, width), angle);
                attackOverlap.Detect();
                for (int i = 0; i < attackOverlap.Count; i++)
                {
                    if (!attackOverlap.Result[i].TryGetComponent<IDamageable>(out var damageable) ||
                        !_damaged.Add(damageable)) continue;
                    if (damageable.OwnerAgent is Ghost) continue;
                    
                    damageData = new DamageData(damage, direction, damageable);
                    damageable.ApplyDamage(damageData);
                }
            }

            ShowBeam(origin, end, width);
            impulseSource.GenerateImpulseWithVelocity(-direction * (Mathf.Lerp(0.3f, 1f, charge) * impulseForce));
            return _damaged.Count > 0;
        }

        private float GetBeamDistance(Vector2 origin, Vector2 direction, float width, Transform owner)
        {
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(wallLayers);
            Physics2D.CircleCast(origin, width * 0.5f, direction, filter, _wallHits, scale);
            foreach (RaycastHit2D hit in _wallHits)
                return hit.distance;
            return scale;
        }

        private void ShowBeam(Vector2 origin, Vector2 end, float width)
        {
            IPoolingService pool = ServiceLocator.GetService<IPoolingService>();
            if (pool?.Pop(beamItem) is RazerBeam beam)
                beam.Play(origin, end, width, fadeMotion, pool);
        }
    }
}
