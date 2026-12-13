using _Members.KJY._01.Scripts.Utils.Cam;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [DisallowMultipleComponent]
    public sealed class ResonanceWaveCamera : CinemachineExtension
    {
        private ResonanceWave _source;
        private float _start;
        private float _duration;
        private float _zoom;
        private float _shake;

        public static ResonanceWaveCamera Begin(Camera output, ResonanceWave source,
            float duration, float zoom, float shake)
        {
            if (output == null) return null;
            CinemachineCamera cam = null;
            if (output.TryGetComponent<CinemachineBrain>(out var brain))
                cam = brain.ActiveVirtualCamera as CinemachineCamera;
            if (cam == null && output.TryGetComponent<InGameCamera>(out var rig))
                cam = rig.CinemachineCamera;
            if (cam == null) return null;

            if (!cam.TryGetComponent<ResonanceWaveCamera>(out var effect))
                effect = cam.gameObject.AddComponent<ResonanceWaveCamera>();

            effect._source = source;
            effect._start = Time.time;
            effect._duration = duration;
            effect._zoom = zoom;
            effect._shake = shake;
            return effect;
        }

        public void Cancel(ResonanceWave source)
        {
            if (_source == source) _source = null;
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize || _source == null) return;
            float elapsed = Time.time - _start;
            float t = elapsed / _duration;
            if (t >= 1f || !_source.isActiveAndEnabled)
            {
                _source = null;
                return;
            }

            // 짧게 당겼다가 파동이 퍼질 때 살짝 더 멀어지고 원래 렌즈로 돌아온다.
            float pulse = t < 0.15f ? Mathf.SmoothStep(0f, 1f, t / 0.15f)
                : t < 0.5f ? Mathf.SmoothStep(1f, -0.46f, (t - 0.15f) / 0.35f)
                : Mathf.SmoothStep(-0.46f, 0f, (t - 0.5f) * 2f);
            state.Lens.OrthographicSize *= 1f - _zoom * pulse;

            float horizontal = Mathf.Sin(elapsed * 2f * Mathf.PI * 11f) * _shake * (1f - t) * (1f - t);
            state.PositionCorrection += state.GetFinalOrientation() * Vector3.right * horizontal;
        }
    }
}
