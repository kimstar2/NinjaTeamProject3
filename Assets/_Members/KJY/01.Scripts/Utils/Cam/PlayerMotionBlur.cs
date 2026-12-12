using _TevLib.FeedbackSystem;
using MoreMountains.FeedbacksForThirdParty;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Members.KJY._01.Scripts.Utils.Cam
{
    [RequireComponent(typeof(Volume), typeof(MMMotionBlurShaker_URP))]
    public class PlayerMotionBlur : AbstractFeedback
    {
        public enum TriggerMode
        {
            Dash,
            AttackHit,
            CameraMovement
        }

        [SerializeField] private TriggerMode mode = TriggerMode.Dash;
        [SerializeField, Range(0f, 1f)] private float cameraMovementIntensity = 0.4f;

        private MMMotionBlurShaker_URP _shaker;
        private MotionBlur _blur;
        private TriggerMode _appliedMode;
        
        private float _endTime;

        public override bool IsPlaying => Time.time < _endTime;

        private void Awake()
        {
            _shaker = GetComponent<MMMotionBlurShaker_URP>();
            if (!GetComponent<Volume>().profile.TryGet(out _blur))
            {
                Debug.LogError("Player Motion Blur의 Volume Profile에 Motion Blur를 추가하세요.", this);
                enabled = false;
            }
        }

        private void OnEnable() => ApplyMode();

        public void SetMode(TriggerMode value)
        {
            mode = value;
            if (isActiveAndEnabled && _blur != null && _appliedMode != mode)
                ApplyMode();
        }

        private void ApplyMode()
        {
            ResetIntensity();
            _appliedMode = mode;
            if (mode == TriggerMode.CameraMovement)
                _blur.intensity.Override(cameraMovementIntensity);
        }

#if UNITY_EDITOR
        private void Update()
        {
            // Inspector edits bypass SetMode while the game is running.
            if (_appliedMode != mode)
                ApplyMode();
            else if (mode == TriggerMode.CameraMovement && _blur.intensity.value != cameraMovementIntensity)
                _blur.intensity.Override(cameraMovementIntensity);
        }
#endif

        public void OnDash() => Pulse(TriggerMode.Dash);

        public override void PlayFeedback() => Pulse(TriggerMode.AttackHit);

        private void Pulse(TriggerMode trigger)
        {
            if (isActiveAndEnabled && mode == trigger)
                _shaker.StartShaking();
            if(trigger == TriggerMode.AttackHit)
                _endTime = Time.time + _shaker.ShakeDuration;
        }

        public override void StopFeedback()
        {
            if (mode == TriggerMode.AttackHit)
            {
                ResetIntensity();
                _endTime = 0;
            }
        }

        protected override void OnDisable() => ResetIntensity();

        private void ResetIntensity()
        {
            if (_blur == null) return;
            if (_shaker != null && _shaker.Shaking)
                _shaker.Stop();
            _blur.intensity.Override(0f);
        }
    }
}
