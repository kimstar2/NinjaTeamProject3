using System;
using _Members.KJY._01.Scripts.Agent;
using _TevLib.FeedbackSystem;
using _TevLib.ModuleSystem;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace _Members.NKY.Scripts
{
    public class KnockbackFeedBack : AbstractFeedback, IFeedbackKB
    {
        [SerializeField] private Ease knockbackEase = Ease.Linear;
        [SerializeField] private float duration;
        
        [SerializeField] private float maxForce = 200;
        [SerializeField] private float decay = 50;
        
        private IVelocityAddable velocityAdder;

        private Vector2 _direction;
        private float _force;
        
        private Tween _tween;

        private void Start()
        {
            velocityAdder = GetComponentInParent<ModuleOwner>().GetModule<AstarMovementModule>();
        }

        public void SetKnockback(Vector2 direction, float force)
        {
            _direction = direction;
            _force = maxForce * (force / decay);
        }
        
        public void SetKnockbackNoLimit(Vector2 direction, float force)
        {
            _direction = direction;
            _force = force;
        }

        public override void PlayFeedback()
        {
            StopFeedback(); // 이전 넉백 정리
            IsPlaying = true;

            float applyValue = _force;
            velocityAdder.SetAddVelocity(_direction * applyValue);

            _tween = DOTween.To(() => applyValue, x =>
                {
                    applyValue = x;
                    velocityAdder.SetAddVelocity(_direction * applyValue);
                }, 0f, duration)
                .SetEase(knockbackEase)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    velocityAdder.SetAddVelocity(Vector2.zero);
                    IsPlaying = false;
                });
        }

        public override void StopFeedback()
        {
            if (_tween != null && _tween.IsActive())
            {
                _tween.Kill();
                velocityAdder.SetAddVelocity(Vector2.zero);
            }
            _tween = null;
            IsPlaying = false;
        }
    }
}