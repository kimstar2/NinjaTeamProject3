using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _TevLib.ServiceLocatorSystem.PoolService;
using Cysharp.Threading.Tasks;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Members.PJH._01.Script.Skill
{
    public class ProjectileSkill : AbstractSkill
    {
        [SerializeField] private CircleOverlap hitArea;
        [SerializeField] private MMF_Player impactFeedback;
        [SerializeField] private LayerMask wallLayers;
        [SerializeField, Min(0.01f)] private float speed = 8f;
        [SerializeField, Min(0.01f)] private float maxTravelDistance = 10f;

        private readonly List<RaycastHit2D> _hits = new();
        private Vector2 _direction;
        private float _remainingDistance;
        private bool _playLaunchFeedback = true;

        [SerializeField] private SpriteRenderer projectileRenderer;
        [SerializeField] private bool useScenePoolFallback;
        private Pool _localPool;

        internal bool UseScenePoolFallback => useScenePoolFallback;

        protected override void Awake()
        {
            base.Awake();
            if (projectileRenderer == null)
                projectileRenderer = GetComponent<SpriteRenderer>();
        }

        internal void SetLocalPool(Pool pool)
        {
            _localPool = pool;
        }

        public override void EndDestroy()
        {
            if (_localPool != null)
                _localPool.Push(this);
            else
                base.EndDestroy();
        }

        public void SetDirection(Vector2 direction)
        {
            _direction = direction.normalized;
        }

        internal void SuppressLaunchFeedback()
        {
            _playLaunchFeedback = false;
        }

        public override void UseSkill()
        {
            UseSkillAsync(destroyCancellationToken).Forget();
        }

        public override async UniTask UseSkillAsync(CancellationToken token)
        {
            if (_direction == Vector2.zero)
            {
                EndDestroy();
                return;
            }

            if (projectileRenderer != null)
                projectileRenderer.enabled = false;

            if (!await CastAfterWarning(token))
                return;

            if (projectileRenderer != null)
                projectileRenderer.enabled = true;

            _remainingDistance = maxTravelDistance;

            if (_playLaunchFeedback && impactFeedback != null)
                impactFeedback.PlayFeedbacks();
        }

        protected override void SetWarningShape(Transform warning, Vector2 spriteSize)
        {
            Vector3 origin = hitArea.TargetTransform.position;
            float length = maxTravelDistance;

            int count = hitArea.Cast(origin, _direction, length, _hits);
            for (int i = 0; i < count; i++)
            {
                if (IsWall(_hits[i].collider))
                    length = Mathf.Min(length, _hits[i].distance);
            }

            warning.position = origin + (Vector3)(_direction * (length * 0.5f));
            warning.right = _direction;
            warning.localScale = new Vector3(
                length / spriteSize.x,
                hitArea.Radius * 2f / spriteSize.y,
                1f);
        }

        private bool IsWall(Collider2D collider)
        {
            return (wallLayers.value & (1 << collider.gameObject.layer)) != 0;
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

                if (IsWall(hit.collider))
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
            _localPool = null;
            _playLaunchFeedback = true;
            _direction = Vector2.zero;
            _remainingDistance = 0f;
        }
    }
}