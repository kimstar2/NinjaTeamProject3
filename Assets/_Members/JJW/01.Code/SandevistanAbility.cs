using System.Collections.Generic;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [DefaultExecutionOrder(-500)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AfterimageTrailJJW))]
    public class SandevistanAbility : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float enemyBulletSpeedMultiplier = 0.02f;

        private readonly Dictionary<Transform, (MissileTarget Target, float Damage, Vector2 Direction)> _hits = new();
        private readonly SandevistanFreezeJJW _freeze = new();
        private AfterimageTrailJJW _trail;
        private double _endTime = double.NegativeInfinity;

        public bool IsActive => isActiveAndEnabled && Time.timeAsDouble < _endTime;

        public float EnemyBulletSpeedMultiplier => IsActive ? Mathf.Clamp01(enemyBulletSpeedMultiplier) : 1f;

        private void Awake()
        {
            _trail = GetComponent<AfterimageTrailJJW>();
        }

        public void Activate()
        {
            if (!isActiveAndEnabled || _trail == null || IsActive)
                return;

            Deactivate();
            _endTime = Time.timeAsDouble + _trail.EmissionDuration;
            if (IsActive) _freeze.Begin();
        }

        private void Update()
        {
            if (double.IsNegativeInfinity(_endTime)) return;

            // FEEL 배경 페이드와 무관하게 실제 정지 종료 프레임에 복원하고 피해를 정산한다.
            if (IsActive)
                _freeze.Tick();
            else
                Deactivate();
        }

        internal void StoreHit(MissileTarget target, float damage, Vector2 direction)
        {
            if (_hits.TryGetValue(target.Root, out var hit))
            {
                if (hit.Target.IsAlive)
                {
                    if (direction == Vector2.zero) direction = hit.Direction;
                    _hits[target.Root] = (hit.Target, hit.Damage + damage, direction);
                    return;
                }
                hit.Target.StopTracking();
            }

            // 평타로 먼저 죽은 적이 풀에서 재사용되어도 이전 피해가 넘어가지 않는다.
            target.TrackDeath();
            _hits[target.Root] = (target, damage, direction);
        }

        public void Deactivate()
        {
            if (double.IsNegativeInfinity(_endTime)) return;
            _endTime = double.NegativeInfinity;

            _freeze.Release();
            foreach (var hit in _hits.Values)
            {
                hit.Target.StopTracking();
                if (hit.Target.IsAlive)
                    hit.Target.TryHit(hit.Damage, hit.Direction, null);
            }
            _hits.Clear();
        }

        private void OnDisable()
        {
            Deactivate();
        }
    }
}
