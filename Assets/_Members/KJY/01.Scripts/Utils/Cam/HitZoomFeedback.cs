using _TevLib.FeedbackSystem;
using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Utils.Cam
{
    public class HitZoomFeedback : AbstractFeedback
    {
        [SerializeField] private CinemachineCamera targetCamera;
        [SerializeField, Min(0f)] private float zoomPercent = 4f;
        [SerializeField] private TweenMotion zoomIn = new TweenMotion { dur = 0.05f, ease = Ease.OutQuad };
        [SerializeField] private TweenMotion zoomOut = new TweenMotion { dur = 0.14f, ease = Ease.OutSine };

        private Sequence _zoom;
        private float _restingSize;

        public override void PlayFeedback()
        {
            if (!isActiveAndEnabled || targetCamera == null)
                return;

            if (_zoom == null)
                _restingSize = targetCamera.Lens.OrthographicSize;
            else
                _zoom.Kill();

            IsPlaying = true;
            float hitSize = _restingSize / (1f + zoomPercent / 100f);
            _zoom = DOTween.Sequence();
            _zoom.Append(TweenSize(hitSize, zoomIn));
            _zoom.Append(TweenSize(_restingSize, zoomOut));
            _zoom.OnComplete(() =>
            {
                IsPlaying = false;
                _zoom = null;
            });
        }

        private Tween TweenSize(float size, TweenMotion motion)
        {
            return DOTween.To(() => targetCamera.Lens.OrthographicSize,
                    value => targetCamera.Lens.OrthographicSize = value, size, motion.dur)
                .SetEase(motion.ease);
        }

        public override void StopFeedback()
        {
            if (_zoom == null)
                return;

            _zoom.Kill();
            _zoom = null;
            if (targetCamera != null)
                targetCamera.Lens.OrthographicSize = _restingSize;
            IsPlaying = false;
        }
    }
}
