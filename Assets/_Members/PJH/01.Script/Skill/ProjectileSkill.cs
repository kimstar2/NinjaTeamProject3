using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.PJH._01.Script.Skill
{
    public class ProjectileSkill : AbstractSkill
    {
        [SerializeField] private CircleOverlap hitArea;
        [SerializeField] private LayerMask wallLayers;
        [SerializeField, Min(0.01f)] private float speed = 8f;
        [SerializeField, Min(0.01f)] private float maxTravelDistance = 10f;

        private readonly List<RaycastHit2D> _hits = new();
        private Vector2 _direction;
        private float _remainingDistance;

        public void SetDirection(Vector2 direction)
        {
            _direction = direction.normalized;
        }

        public override void UseSkill()
        {
            if (_direction == Vector2.zero)
            {
                EndDestroy();
                return;
            }

            _remainingDistance = maxTravelDistance;
        }

        public override UniTask UseSkillAsync(CancellationToken token)
        {
            if (token.IsCancellationRequested)
                EndDestroy();
            else
                UseSkill();

            return UniTask.CompletedTask;
        }

        private void FixedUpdate()
        {
            if (_remainingDistance <= 0f)
                return;

            float step = Mathf.Min(speed * Time.fixedDeltaTime, _remainingDistance);
            int count = hitArea.Cast(hitArea.TargetTransform.position, _direction, step, _hits);

            float nearestDistance = float.PositiveInfinity;
            IDamageable nearestTarget = null;

            for (int i = 0; i < count; i++)
            {
                RaycastHit2D hit = _hits[i];
                if (hit.distance >= nearestDistance)
                    continue;

                bool isWall = (wallLayers.value & (1 << hit.collider.gameObject.layer)) != 0;
                if (isWall)
                {
                    nearestDistance = hit.distance;
                    nearestTarget = null;
                }
                else if (hit.collider.TryGetComponent<IDamageable>(out var target))
                {
                    nearestDistance = hit.distance;
                    nearestTarget = target;
                }
            }

            if (nearestDistance <= step)
            {
                _remainingDistance = 0f;
                transform.position += (Vector3)(_direction * nearestDistance);

                if (nearestTarget != null)
                    ApplySkillHit(nearestTarget, _direction);

                EndDestroy();
                return;
            }

            transform.position += (Vector3)(_direction * step);
            _remainingDistance -= step;

            if (_remainingDistance <= 0f)
                EndDestroy();
        }

        private void OnDisable()
        {
            _direction = Vector2.zero;
            _remainingDistance = 0f;
        }
    }
}