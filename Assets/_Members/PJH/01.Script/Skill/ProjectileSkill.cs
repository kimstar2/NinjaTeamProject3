using System;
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
        private readonly HashSet<IDamageable> _piercedTargets = new();
        private Vector2 _direction;
        private Transform _aimTarget;
        private Quaternion _aimOffset;
        private SpriteRenderer _warningRenderer;
        private float _remainingDistance;
        private bool _playLaunchFeedback = true;

        [SerializeField] private SpriteRenderer projectileRenderer;
        [SerializeField] private bool useScenePoolFallback;
        private Pool _localPool;

        private Action<Vector2> _onLaunched; 
        private Material _defaultProjectileMaterial;

        public bool UseScenePoolFallback => useScenePoolFallback;

        protected override void Awake()
        {
            base.Awake();
            if (projectileRenderer == null)
                projectileRenderer = GetComponent<SpriteRenderer>();

            if (rangeWarning != null)
                rangeWarning.TryGetComponent(out _warningRenderer);
            
            if(projectileRenderer != null)
                _defaultProjectileMaterial = projectileRenderer.sharedMaterial;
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


        public void SetLaunchCallBack(Action<Vector2> callBack)
        {
            _onLaunched = callBack;
        }

        public void SetDirection(Vector2 direction)
        {
            _direction = direction.normalized;

            if (projectileRenderer != null && _direction != Vector2.zero)
                projectileRenderer.transform.right = _direction;
        }

        public void AimAt(Transform target, float angleOffset, bool trackDuringCast)
        {
            _aimOffset = Quaternion.AngleAxis(angleOffset, Vector3.forward);
            _aimTarget = trackDuringCast ? target : null;
            UpdateAimDirection(target);
        }

        private void UpdateAimDirection(Transform target)
        {
            Vector2 aim = target.position - transform.position;
            if (aim != Vector2.zero)
                SetDirection(_aimOffset * (Vector3)aim);
        }

        public void SuppressLaunchFeedback()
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

            if (_aimTarget != null)
                UpdateAimDirection(_aimTarget);
            _aimTarget = null;

            ChangeMaterial();
            ShowLight();

            _remainingDistance = maxTravelDistance;
            _onLaunched?.Invoke(_direction);

            if (_playLaunchFeedback)
            {
                PlayActivationSound();

                if (impactFeedback != null)
                    impactFeedback.PlayFeedbacks();
            }
        }

        private void LateUpdate()
        {
            if (_aimTarget == null)
                return;

            UpdateAimDirection(_aimTarget);
            if (_warningRenderer != null && _warningRenderer.gameObject.activeInHierarchy && _warningRenderer.sprite != null)
                SetWarningShape(_warningRenderer.transform, _warningRenderer.sprite.bounds.size);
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

        private void ChangeMaterial()
        {
            Material shotMaterial = ActiveSkillData.projectileMaterial;
            
            projectileRenderer.sharedMaterial = shotMaterial != null ?
                shotMaterial : _defaultProjectileMaterial;

            projectileRenderer.enabled = true;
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

            bool pierces = ActiveSkillData.pierceTargets;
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
                else if (!pierces && hit.collider.TryGetComponent<IDamageable>(out var target))
                {
                    nearestDistance = hit.distance;
                    nearestTarget = target;
                }
            }

            if (pierces)
            {
                // The nearest wall limits which targets this step can reach.
                for (int i = 0; i < count; i++)
                {
                    RaycastHit2D hit = _hits[i];
                    if (hit.distance < nearestDistance && hit.collider != null &&
                        hit.collider.TryGetComponent<IDamageable>(out var target) &&
                        _piercedTargets.Add(target))
                    {
                        ApplySkillHit(target, _direction);
                        PlayImpactSound();
                    }
                }
            }

            if (nearestDistance <= step)
            {
                _remainingDistance = 0f;
                transform.position += (Vector3)(_direction * nearestDistance);

                PlayImpactSound();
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
            _piercedTargets.Clear();
            _localPool = null;
            _onLaunched = null;
            _playLaunchFeedback = true;
            _aimTarget = null;
            _direction = Vector2.zero;
            _remainingDistance = 0f;
        }
    }
}