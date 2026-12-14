using System.Collections.Generic;
using _Members.CJY.Scripts;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Player;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.FeedbackSystem;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    public sealed class NovaBurst : PlayerSkills
    {
        [SerializeField, Min(0.1f)] private float radius = 8f;
        [SerializeField, Min(1)] private int damage = 30;
        [SerializeField, Min(0.01f)] private float chargeTime = 0.5f;
        [SerializeField, Min(0f)] private float cooldown = 3f;
        [SerializeField, Range(0f, 1f)] private float chargeSlowAmount = 0.45f;
        [SerializeField, Range(0f, 0.3f)] private float chargeZoomAmount = 0.1f;
        [SerializeField] private SkillGuides guides = new();
        [SerializeField] private CircleOverlap area;
        [SerializeField] private NovaBurstFeedback visual;
        [SerializeField] private FeedbackPlayer impact;

        private readonly HashSet<Transform> _hit = new();
        private readonly List<Collider2D> _overflow = new();
        private PlayerController _caster;
        private StatUnit _speed;
        private StatModifier _slow;
        private NovaBurstZoom _zoom;
        private float _started;
        private float _readyAt;

        public override bool CanReturnToPool => _caster == null && !visual.HasActiveEffects;

        public override void ResetItem()
        {
            _readyAt = 0f;
        }

        protected override void OnUseSkill()
        {
            if (_caster != null || Time.time < _readyAt || transform.parent == null) return;

            var player = transform.parent.GetComponentInParent<PlayerController>();
            if (player == null || player.IsDead || !player.isActiveAndEnabled) return;

            _caster = player;
            _started = Time.time;
            transform.position = player.transform.position;
            area.SetRadius(radius);
            if (chargeSlowAmount > 0f && player.AgentStats.TryGetStat(StatType.Speed, out _speed))
            {
                _slow = new StatModifier(-chargeSlowAmount, StatModType.PercentMulti, this);
                _speed.AddModifier(_slow);
            }
            if (chargeZoomAmount > 0f)
                _zoom = NovaBurstZoom.Begin(player.Camera, this, chargeTime, chargeZoomAmount);
            visual.BeginCharge();
        }

        private void LateUpdate()
        {
            if (_caster == null) return;
            if (_caster.IsDead || !_caster.isActiveAndEnabled || !transform.IsChildOf(_caster.transform))
            {
                CancelCast();
                return;
            }

            transform.position = _caster.transform.position;
            float progress = (Time.time - _started) / chargeTime;
            if (progress < 1f)
            {
                visual.ShowCharge(progress);
                guides.Nova(transform, area.TargetTransform.position, area.Radius, progress);
                return;
            }

            var player = _caster;
            EndCharge(detonated: true);
            _readyAt = Time.time + cooldown;
            impact.PlayAllFeedback();
            ApplyBurst(player);
        }

        private void ApplyBurst(PlayerController player)
        {
            Vector2 center = area.TargetTransform.position;
            area.Detect();
            IReadOnlyList<Collider2D> hits = area.Result;
            int count = area.Count;
            if (count == area.Result.Length)
            {
                count = Physics2D.OverlapCircle(center, area.Radius, area.ContactFilter, _overflow);
                hits = _overflow;
            }

            _hit.Clear();
            var combo = player.GetModule<ComboStatApplier>();
            var sandevistan = player.GetComponent<SandevistanAbility>();
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = hits[i];
                // 레이어 설정이 바뀌어도 시전자와 플레이어는 피해 대상에서 제외한다.
                if (hit == null || hit.transform.IsChildOf(player.transform)) continue;

                var agent = hit.GetComponentInParent<AbstractAgent>();
                MissileTarget target;
                if (agent != null)
                {
                    if (agent is PlayerController || !_hit.Add(agent.transform)) continue;
                    target = new MissileTarget(agent);
                }
                else
                {
                    var boss = hit.GetComponentInParent<BossHealth>();
                    if (boss == null || !_hit.Add(boss.transform)) continue;
                    target = new MissileTarget(boss, hit);
                }

                if (!target.IsAlive) continue;
                Vector2 direction = (target.Center - center).normalized;
                if (direction == Vector2.zero) direction = Vector2.up;
                if (target.TryHit(damage, direction, combo, sandevistan) && target.IsAlive)
                    visual.ApplyKnockback(target, direction);
            }
        }

        private void EndCharge(bool detonated = false)
        {
            guides.Clear();
            _caster = null;
            if (_slow != null)
            {
                _speed.RemoveModifier(_slow);
                _slow = null;
                _speed = null;
            }
            if (_zoom != null) _zoom.End(this, detonated);
            if (!detonated) _zoom = null;
        }

        private void CancelCast()
        {
            EndCharge();
            if (impact != null) impact.StopAllFeedback();
        }

        private void OnDisable() => CancelCast();

        private void OnTransformParentChanged()
        {
            if (Application.isPlaying) CancelCast();
        }
    }
}
