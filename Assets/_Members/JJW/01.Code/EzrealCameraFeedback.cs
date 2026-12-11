using _Members.KJY._01.Scripts.Utils.Cam;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [DisallowMultipleComponent]
    public class EzrealCameraFeedback : CinemachineExtension
    {
        private const float ZoomInTime = 0.4f;
        private const float ZoomOutTime = 0.16f;
        private const float RecoilTime = 0.24f;
        private const float ChargeShakeHz = 7f;

        private EzrealSkill _source;
        private bool _charging;
        private float _startTime;
        private float _startZoom;
        private Vector3 _recoilDirection;

        public static EzrealCameraFeedback ForCamera(Camera outputCamera)
        {
            if (outputCamera == null)
                return null;

            CinemachineCamera vcam = null;
            if (outputCamera.TryGetComponent<CinemachineBrain>(out var brain))
                vcam = brain.ActiveVirtualCamera as CinemachineCamera;
            if (vcam == null && outputCamera.TryGetComponent<InGameCamera>(out var rig))
                vcam = rig.CinemachineCamera;
            if (vcam == null)
                return null;

            return vcam.TryGetComponent<EzrealCameraFeedback>(out var feedback)
                ? feedback
                : vcam.gameObject.AddComponent<EzrealCameraFeedback>();
        }

        public void BeginCharge(EzrealSkill source)
        {
            _startZoom = CurrentZoom();
            _source = source;
            _charging = true;
            _startTime = Time.time;
        }

        public void PlayShot(EzrealSkill source, Vector2 direction)
        {
            _startZoom = CurrentZoom();
            _source = source;
            _charging = false;
            _startTime = Time.time;
            _recoilDirection = -direction.normalized;
        }

        public void StopEffect(EzrealSkill source)
        {
            if (_source == source)
                _source = null;
        }

        private float CurrentZoom()
        {
            if (_source == null)
                return 0f;

            float elapsed = Time.time - _startTime;
            return _charging
                ? Mathf.SmoothStep(_startZoom, _source.ChargeZoomAmount, elapsed / ZoomInTime)
                : Mathf.SmoothStep(_startZoom, 0f, elapsed / ZoomOutTime);
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize || _source == null)
                return;

            float elapsed = Time.time - _startTime;
            if (!_charging && elapsed >= RecoilTime)
            {
                _source = null;
                return;
            }

            state.Lens.OrthographicSize *= 1f - CurrentZoom();
            if (_charging)
            {
                float envelope = Mathf.SmoothStep(0f, 1f, elapsed / ZoomInTime);
                float wave = Mathf.Sin(elapsed * ChargeShakeHz * 2f * Mathf.PI);
                Vector3 right = state.GetFinalOrientation() * Vector3.right;
                state.PositionCorrection += right * (wave * envelope * _source.ChargeShakeAmplitude);
            }
            else
            {
                float progress = elapsed / RecoilTime;
                float falloff = 1f - progress;
                float kick = Mathf.Cos(progress * 2f * Mathf.PI) * falloff * falloff;
                state.PositionCorrection += _recoilDirection * (kick * _source.FireShakeAmplitude);
            }
        }
    }
}
