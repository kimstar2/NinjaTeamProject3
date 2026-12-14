using System.Collections.Generic;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.NKY.Scripts;
using _TevLib.FeedbackSystem;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Members.JJW._01.Code
{
    [DefaultExecutionOrder(100)]
    public sealed class NovaBurstFeedback : AbstractFeedback
    {
        [SerializeField] private CircleOverlap area;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Light2D spill;
        [SerializeField] private ParticleSystem burstParticles;
        [SerializeField] private Sprite[] chargeFrames;
        [SerializeField] private Sprite[] burstFrames;
        [SerializeField, Min(0.01f)] private float frameDuration = 0.05f;
        [Tooltip("자체 넉백 피드백이 없는 적에게 적용할 밀림 거리")]
        [SerializeField, Min(0f)] private float knockbackDistance = 2.5f;
        [SerializeField, Min(0.01f)] private float knockbackDuration = 0.22f;

        private static readonly int LightPhase = Shader.PropertyToID("_LightPhase");
        private readonly List<(MissileTarget target, Rigidbody2D body, Vector2 direction)> _pushes = new();
        private MaterialPropertyBlock _light;
        private float _pushProgress;
        private Vector3 _center;
        private float _startTime;

        public bool HasActiveEffects => IsPlaying || _pushes.Count > 0 ||
            (burstParticles != null && burstParticles.IsAlive(true));

        public void BeginCharge()
        {
            StopFeedback();
            visual.transform.localPosition = Vector3.zero;
            Vector3 scale = visual.transform.parent.lossyScale;
            float diameter = 2f * area.Radius / burstFrames[0].bounds.size.x;
            visual.transform.localScale = new Vector3(diameter / Mathf.Abs(scale.x), diameter / Mathf.Abs(scale.y), 1f);
            ShowCharge(0f);
            visual.enabled = true;
        }

        public void ShowCharge(float progress)
        {
            visual.sprite = chargeFrames[(int)(progress * chargeFrames.Length)];
            SetLightPhase(progress - 1f);
        }

        public override void PlayFeedback()
        {
            _center = area.TargetTransform.position;
            _startTime = Time.time;
            _pushProgress = 0f;
            SetLightPhase(0f);
            IsPlaying = true;
            visual.sprite = burstFrames[0];
            if (burstParticles != null) burstParticles.Play(true);
            visual.enabled = true;
        }

        // 충전은 -1~0, 폭발은 0~1. 재생 속도를 바꿔도 빛과 스프라이트가 함께 움직인다.
        private void SetLightPhase(float phase)
        {
            if (spill != null)
            {
                spill.enabled = true;
                spill.intensity = phase < 0f ? .15f : 1.1f * (1f - phase);
            }
            _light ??= new MaterialPropertyBlock();
            _light.SetFloat(LightPhase, phase);
            visual.SetPropertyBlock(_light);
        }

        internal void ApplyKnockback(MissileTarget target, Vector2 direction)
        {
            // 일반 적은 DamageData.Direction을 받아 자신의 피격 피드백에서 이미 밀려난다.
            if (knockbackDistance <= 0f || target.Root.GetComponentInChildren<KnockbackFeedBack>() != null)
                return;

            target.Root.TryGetComponent<Rigidbody2D>(out var body);
            if (body != null && (body.bodyType == RigidbodyType2D.Static || !body.simulated)) return;
            _pushes.Add((target, body, direction));
        }

        private void FixedUpdate()
        {
            if (_pushes.Count == 0) return;

            // 처음에 강하게 밀고 감속한다. 매 물리 프레임의 이동량만 더한다.
            float remaining = 1f - _pushProgress;
            _pushProgress = Mathf.Min(1f, _pushProgress + Time.fixedDeltaTime / knockbackDuration);
            float next = 1f - _pushProgress;
            float step = (remaining * remaining - next * next) * knockbackDistance;
            foreach (var (target, body, direction) in _pushes)
            {
                if (!target.IsAlive) continue;
                if (body != null)
                    body.MovePosition(body.position + direction * step);
                else
                    target.Root.position += (Vector3)(direction * step);
            }

            if (_pushProgress >= 1f) _pushes.Clear();
        }

        private void LateUpdate()
        {
            if (!IsPlaying) return;
            float frameTime = (Time.time - _startTime) / frameDuration;
            int frame = Mathf.FloorToInt(frameTime);
            if (frame >= burstFrames.Length)
            {
                if (spill != null) spill.enabled = false;
                visual.enabled = false;
                visual.SetPropertyBlock(null);
                IsPlaying = false;
                return;
            }

            // 충전은 플레이어를 따라가고 폭발은 판정 지점에 고정한다.
            visual.transform.position = _center;
            visual.sprite = burstFrames[frame];
            SetLightPhase(frameTime / burstFrames.Length);
        }

        public override void StopFeedback()
        {
            IsPlaying = false;
            _pushes.Clear();
            if (burstParticles != null)
                burstParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (visual == null) return;
            if (spill != null) spill.enabled = false;
            visual.enabled = false;
            visual.SetPropertyBlock(null);
        }
    }
}
