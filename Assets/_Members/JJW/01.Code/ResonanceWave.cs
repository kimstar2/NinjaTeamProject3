using System.Collections.Generic;
using _Members.CJY.Scripts;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Player;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    // BossMover가 이번 물리 프레임에 지정한 이동 속도에 감속을 한 번만 적용한다.
    [DefaultExecutionOrder(100)]
    public sealed class ResonanceWave : PlayerSkills
    {
        [SerializeField] private CircleOverlap area;
        [SerializeField] private SkillGuides guides = new();
        [SerializeField, Min(0.1f)] private float radius = 9f;
        [SerializeField, Min(0.05f)] private float travelTime = 0.58f;
        [SerializeField, Min(0f)] private float cooldown = 6f;
        [SerializeField, Range(0f, 1f)] private float slowAmount = 0.3f;
        [SerializeField, Min(0.01f)] private float slowDuration = 5f;
        [SerializeField, Min(0f)] private float knockbackDistance = 2.4f;
        [SerializeField, Min(0.01f)] private float knockbackDuration = 0.22f;
        [SerializeField, Range(0f, 0.25f)] private float zoom = 0.12f;
        [SerializeField, Min(0f)] private float shake = 0.24f;

        private const float FadeTime = 0.22f;
        private readonly List<Collider2D> _overflow = new();
        private readonly HashSet<Transform> _hit = new();
        private readonly List<WaveHit> _effects = new();
        private PlayerController _caster;
        private ResonanceWaveCamera _camera;
        private Vector3 _origin;
        private float _start;
        private float _readyAt;
        private bool _spreading;

        public override bool CanReturnToPool => !_spreading && _effects.Count == 0;

        public override void ResetItem()
        {
            _readyAt = 0f;
        }

        protected override void OnUseSkill()
        {
            if (_spreading || Time.time < _readyAt) return;
            var player = GetComponentInParent<PlayerController>();
            if (player == null || !player.isActiveAndEnabled || player.IsDead) return;

            _caster = player;
            _origin = player.transform.position;
            _start = Time.time;
            _readyAt = _start + cooldown;
            _hit.Clear();
            area.SetRadius(0f);
            _spreading = true;
            _camera = ResonanceWaveCamera.Begin(player.Camera, this, travelTime, zoom, shake);
        }

        private void LateUpdate()
        {
            if (!_spreading && _effects.Count == 0) return;
            if (_caster == null || !_caster.isActiveAndEnabled || _caster.IsDead)
            {
                Cancel();
                return;
            }

            if (_spreading)
            {
                // 표시와 판정은 같은 원점과 반경을 쓴다. 시전 후 플레이어가 이동해도 원점은 고정한다.
                float elapsed = Time.time - _start;
                float progress = Mathf.Clamp01(elapsed / travelTime);
                float front = radius * progress * (1.45f - 0.45f * progress);
                area.TargetTransform.position = _origin;
                if (elapsed <= travelTime || area.Radius < radius)
                    Detect(front);

                float opacity = Mathf.SmoothStep(1f, 0f, (elapsed - travelTime) / FadeTime);
                if (opacity > 0f)
                    guides.Wave(transform, _origin, radius, front, opacity);
                else
                {
                    _spreading = false;
                    guides.Clear();
                    _hit.Clear();
                    transform.localPosition = Vector3.zero;
                }
            }

            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                WaveHit effect = _effects[i];
                if (!effect.Target.IsAlive || Time.time >= effect.Until)
                    RemoveEffect(i);
            }
        }

        private void Detect(float front)
        {
            area.SetRadius(front);
            area.Detect();
            int count = area.Count;
            IReadOnlyList<Collider2D> hits = area.Result;
            if (count == area.Result.Length)
            {
                count = Physics2D.OverlapCircle(_origin, front, area.ContactFilter, _overflow);
                hits = _overflow;
            }

            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (hit == null || hit.transform.IsChildOf(_caster.transform)) continue;
                // Boss1의 본체는 Enemy 레이어이므로 레이어 대신 BossHealth로 구별한다.
                var boss = hit.GetComponentInParent<BossHealth>();
                var agent = boss == null ? hit.GetComponentInParent<AbstractAgent>() : null;
                if (boss == null && (agent == null || agent is PlayerController)) continue;
                var root = boss != null ? boss.transform : agent.transform;
                if (!_hit.Add(root)) continue;

                var target = boss != null ? new MissileTarget(boss, hit) : new MissileTarget(agent);
                if (!target.IsAlive) continue;

                // 쿨타임을 짧게 설정해도 동일한 스킬의 감속은 중첩하지 않고 갱신한다.
                for (int j = _effects.Count - 1; j >= 0; j--)
                    if (_effects[j].Target.Root == root) RemoveEffect(j);

                var effect = new WaveHit { Target = target, Until = Time.time + slowDuration };
                target.TrackDeath();
                root.TryGetComponent(out effect.Body);
                if (boss != null)
                    effect.Boss = boss.GetComponent<BossMover>();
                else
                {
                    Vector2 dir = target.Center - (Vector2)_origin;
                    effect.Push = (dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.up) * knockbackDistance;
                    var stats = agent.GetModule<AgentStats>();
                    if (stats != null && stats.TryGetStat(StatType.Speed, out effect.Speed))
                    {
                        effect.Slow = new StatModifier(-slowAmount, StatModType.PercentMulti, this);
                        effect.Speed.AddModifier(effect.Slow);
                    }
                }
                _effects.Add(effect);
            }
        }

        private void FixedUpdate()
        {
            foreach (var effect in _effects)
            {
                if (Time.time >= effect.Until || !effect.Target.IsAlive) continue;
                var body = effect.Body;
                if (body != null && (!body.simulated || body.bodyType == RigidbodyType2D.Static ||
                    (body.constraints & RigidbodyConstraints2D.FreezePosition) == RigidbodyConstraints2D.FreezePosition))
                    continue;

                if (effect.Boss != null)
                {
                    if (effect.Boss.isActiveAndEnabled && body != null)
                        body.linearVelocity *= 1f - slowAmount;
                    continue;
                }

                if (effect.Remaining <= 0f || effect.Push == Vector2.zero) continue;
                float prev = effect.Remaining;
                effect.Remaining = Mathf.Max(0f, prev - Time.fixedDeltaTime / knockbackDuration);
                Vector2 step = effect.Push * (prev * prev - effect.Remaining * effect.Remaining);
                if (body != null)
                    body.MovePosition(body.position + step);
                else
                    effect.Target.Root.position += (Vector3)step;
            }
        }

        private void RemoveEffect(int index)
        {
            var effect = _effects[index];
            effect.Target.StopTracking();
            effect.Speed?.RemoveModifier(effect.Slow);
            _effects.RemoveAt(index);
        }

        private void Cancel()
        {
            if (_camera != null) _camera.Cancel(this);
            if (_spreading)
            {
                area.SetRadius(radius);
                if (transform.parent != null) transform.localPosition = Vector3.zero;
            }
            _spreading = false;
            _caster = null;
            _hit.Clear();
            guides.Clear();
            for (int i = _effects.Count - 1; i >= 0; i--) RemoveEffect(i);
        }

        private void OnDisable() => Cancel();

        private void OnTransformParentChanged()
        {
            if (Application.isPlaying) Cancel();
        }

        private sealed class WaveHit
        {
            public MissileTarget Target;
            public float Until;
            public StatUnit Speed;
            public StatModifier Slow;
            public BossMover Boss;
            public Rigidbody2D Body;
            public Vector2 Push;
            public float Remaining = 1f;
        }
    }
}
