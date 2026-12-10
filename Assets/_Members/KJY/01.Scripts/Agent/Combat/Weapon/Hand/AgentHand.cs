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
        [SerializeField] private BaseOverlap attackOverlap;
        // [SerializeField] private 

        [Header("Tween Setting")]
        [SerializeField] private TweenMotion outwardMotion;
        [SerializeField] private TweenMotion returnMotion;

        [Header("Event Setting")]
        [SerializeField] private UnityEvent onHit;

        private readonly HashSet<IDamageable> _hitTargets = new HashSet<IDamageable>();
        private Vector3 _originPos;
        private Sequence _attackSequence;

        public event Action<DamageData> OnAttackSuccess;
        public event Action OnAttackMotionEnd;
        public event Action OnAttackEnd;

        private void Awake() => _originPos = transform.localPosition;

        public void Attack(Vector2 pos)
        {
            _attackSequence?.Kill();
            _hitTargets.Clear();
            transform.localPosition = _originPos;
            float distance = Vector2.Distance(pos, transform.position);
            Vector3 end = Vector3.right * Mathf.Clamp(distance, attackRange.x, attackRange.y);

            _attackSequence = DOTween.Sequence();
            _attackSequence.Append(transform.DOLocalMove(end, outwardMotion.dur)
                .SetEase(outwardMotion.ease)
                .OnUpdate(DetectHits)
                .OnComplete(() => OnAttackEnd?.Invoke()));
            _attackSequence.Append(transform.DOLocalMove(_originPos, returnMotion.dur)
                .SetEase(returnMotion.ease));
            _attackSequence.OnComplete(() => OnAttackMotionEnd?.Invoke());

            DetectHits();
        }

        private void DetectHits()
        {
            attackOverlap.Detect();
            for (int i = 0; i < attackOverlap.Count; i++)
            {
                if (attackOverlap.Result[i].TryGetComponent(out IDamageable target) && _hitTargets.Add(target))
                {
                    var damage = new DamageData(2f, transform.right,target);
                    target.ApplyDamage(damage);
                    onHit?.Invoke();
                    OnAttackSuccess?.Invoke(damage);
                }
            }
        }

        private void OnDisable()
        {
            _attackSequence?.Kill();
            _attackSequence = null;
            _hitTargets.Clear();
            transform.localPosition = _originPos;
        }
    }
}
