using _Members.KJY._01.Scripts.Utils.Cam;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [DisallowMultipleComponent]
    public sealed class SandevistanCameraJJW : CinemachineExtension
    {
        private SandevistanFXBindingsJJW _source;
        private double _start;
        private double _end;
        private bool _released;

        public static SandevistanCameraJJW Begin(SandevistanFXBindingsJJW source, float duration)
        {
            Camera output = Camera.main;
            if (output == null) return null;

            CinemachineCamera cam = null;
            if (output.TryGetComponent<CinemachineBrain>(out var brain))
                cam = brain.ActiveVirtualCamera as CinemachineCamera;
            if (cam == null && output.TryGetComponent<InGameCamera>(out var rig))
                cam = rig.CinemachineCamera;
            if (cam == null) return null;

            if (!cam.TryGetComponent<SandevistanCameraJJW>(out var effect))
                effect = cam.gameObject.AddComponent<SandevistanCameraJJW>();

            effect._source = source;
            effect._released = false;
            effect._start = Time.timeAsDouble;
            effect._end = effect._start + duration;
            return effect;
        }

        public bool IsFollowing(SandevistanFXBindingsJJW source) => _source == source;

        public void Cancel(SandevistanFXBindingsJJW source)
        {
            if (_source == source) _source = null;
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize || _source == null) return;

            double now = Time.timeAsDouble;
            float elapsed = (float)(now - _start);
            if (!_released && now >= _end)
            {
                _released = true;
                _end = now;
            }
            float release = (float)(now - _end);
            if (release >= 0.36f || !_source.isActiveAndEnabled)
            {
                _source = null;
                return;
            }

            // 시작은 빠르게 당겼다 풀고, 종료는 누적 피해가 들어가는 순간 가장 가깝게 잡는다.
            float entry = Pulse(elapsed - 0.08f, 0.08f, 0.26f) * _source.StartZoom;
            float exit = Pulse(release, 0.12f, 0.36f) * _source.EndZoom;
            state.Lens.OrthographicSize *= 1f - Mathf.Max(entry, exit);

            Vector3 offset = Shake(elapsed, 0.19f) * _source.StartShake
                - Shake(release, 0.26f) * _source.EndShake;
            state.PositionCorrection += state.GetFinalOrientation() * offset;
        }

        private static float Pulse(float time, float attack, float decay)
        {
            return Mathf.SmoothStep(1f, 0f, time < 0f ? -time / attack : time / decay);
        }

        private static Vector3 Shake(float time, float duration)
        {
            if (time < 0f || time >= duration) return Vector3.zero;
            float falloff = 1f - time / duration;
            float phase = time * Mathf.PI * 2f;
            return new Vector3(Mathf.Cos(phase * 17f), 0.55f * Mathf.Sin(phase * 23f), 0f)
                * (falloff * falloff);
        }
    }
}
