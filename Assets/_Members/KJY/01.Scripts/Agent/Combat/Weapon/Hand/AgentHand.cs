using System;
using System.Collections.Generic;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Utils;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon.Hand
{
    public class AgentHand : MonoBehaviour
    {
        [field: SerializeField] public bool IsRightHand { get; private set; }
        [SerializeField, MinMaxRangeSlider(1f, 10f)] private Vector2 attackRange;
        [SerializeField] private CircleOverlap attackOverlap;
        [SerializeField] private float damage = 10f;

        [Header("Tween Setting")]
        [SerializeField] private TweenMotion outwardMotion;
        [SerializeField] private TweenMotion returnMotion;

        [Header("Event Setting")]
        [SerializeField] private UnityEvent onHit;

        private readonly List<RaycastHit2D> _castHits = new List<RaycastHit2D>();
        private Vector2 _previousCenter;
        private Vector3 _originPos;
        private Tween _motion;
        private float _attackDamage;

        public event Action<DamageData> OnAttackSuccess;
        public event Action OnAttackMotionEnd;
        public event Action OnAttackEnd;

        private void Awake() => _originPos = transform.localPosition;

        public void Attack(Vector2 pos, float? damageOverride = null)
        {
            _attackDamage = damageOverride ?? damage;
            _motion?.Kill();
            transform.localPosition = _originPos;
            float distance = Vector2.Distance(pos, transform.position);
            Vector3 end = Vector3.right * Mathf.Clamp(distance, attackRange.x, attackRange.y);

            _previousCenter = attackOverlap.TargetTransform.position;
            _motion = transform.DOLocalMove(end, outwardMotion.dur)
                .SetEase(outwardMotion.ease)
                .OnUpdate(CheckOutwardMotion);

            CheckOutwardMotion();
        }

        private void CheckOutwardMotion()
        {
            Vector2 center = attackOverlap.TargetTransform.position;
            IDamageable target = FindFirstTarget(center);
            _previousCenter = center;
            if (target == null && !_motion.IsComplete()) return;

            _motion.Kill();
            _motion = transform.DOLocalMove(_originPos, returnMotion.dur)
                .SetEase(returnMotion.ease)
                .OnComplete(() => OnAttackMotionEnd?.Invoke());

            if (target != null)
            {
                var damageData = new DamageData(_attackDamage, transform.right, target);
                target.ApplyDamage(damageData);
                onHit?.Invoke();
                OnAttackSuccess?.Invoke(damageData);
            }
            OnAttackEnd?.Invoke();
        }

        private IDamageable FindFirstTarget(Vector2 center)
        {
            Vector2 step = center - _previousCenter;
            float distance = step.magnitude;
            if (distance > 0f)
            {
                Vector2 direction = step / distance;
                int count = attackOverlap.Cast(_previousCenter, direction, distance, _castHits);
                for (int i = 0; i < count; i++)
                {
                    RaycastHit2D hit = _castHits[i];
                    if (!TryGetTarget(hit.collider, out IDamageable target)) continue;

                    Vector2 contactCenter = _previousCenter + direction * hit.distance;
                    transform.position += (Vector3)(contactCenter - center);
                    return target;
                }
                return null;
            }

            attackOverlap.Detect();
            for (int i = 0; i < attackOverlap.Count; i++)
            {
                if (TryGetTarget(attackOverlap.Result[i], out IDamageable target)) return target;
            }
            return null;
        }

        private bool TryGetTarget(Collider2D col, out IDamageable target)
        {
            return col.TryGetComponent(out target) &&
                (target.OwnerAgent == null || !transform.IsChildOf(target.OwnerAgent.transform));
        }

        private void OnDisable()
        {
            _motion?.Kill();
            _motion = null;
            transform.localPosition = _originPos;
        }
    }
}
