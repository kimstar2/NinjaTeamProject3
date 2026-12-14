using _TevLib.Extension.Feedbacks;
using _TevLib.FeedbackSystem.Feedbacks;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat
{
    public sealed class HitReaction : MonoBehaviour
    {
        [SerializeField] private HealthCompo health;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private Material blinkMaterial;
        [SerializeField] private ParticleFeedback blood;
        [SerializeField] private SoundFeedback impact;
        [SerializeField, Min(0f)] private float whiteDuration = 0.08f;

        private Material _original;
        private float _restoreAt;
        private float _nextSound;

        private void OnEnable()
        {
            _nextSound = 0f;
            health.OnHit += OnHit;
        }

        private void OnHit(DamageData damage)
        {
            if (damage.Damage <= 0f) return;

            if (body.sharedMaterial != blinkMaterial)
                _original = body.sharedMaterial;
            body.sharedMaterial = blinkMaterial;
            _restoreAt = Time.time + whiteDuration;
            blood.SetPosAndPlay(body.bounds.center);

            if (Time.unscaledTime < _nextSound) return;
            _nextSound = Time.unscaledTime + 0.07f;
            impact.PlayFeedback();
        }

        private void LateUpdate()
        {
            if (_original != null && Time.time >= _restoreAt)
                Restore();
        }

        private void Restore()
        {
            if (body != null && _original != null && body.sharedMaterial == blinkMaterial)
                body.sharedMaterial = _original;
            _original = null;
        }

        private void OnDisable()
        {
            health.OnHit -= OnHit;
            Restore();
        }
    }
}
