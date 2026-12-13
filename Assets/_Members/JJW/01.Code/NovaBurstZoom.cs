using _Members.KJY._01.Scripts.Utils.Cam;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [DisallowMultipleComponent]
    public sealed class NovaBurstZoom : CinemachineExtension
    {
        private NovaBurst _source;
        private float _startTime;
        private float _duration;
        private float _amount;

        public static NovaBurstZoom Begin(Camera output, NovaBurst source, float duration, float amount)
        {
            if (output == null) return null;
            CinemachineCamera cam = null;
            if (output.TryGetComponent<CinemachineBrain>(out var brain))
                cam = brain.ActiveVirtualCamera as CinemachineCamera;
            if (cam == null && output.TryGetComponent<InGameCamera>(out var rig))
                cam = rig.CinemachineCamera;
            if (cam == null) return null;

            if (!cam.TryGetComponent<NovaBurstZoom>(out var zoom))
                zoom = cam.gameObject.AddComponent<NovaBurstZoom>();

            zoom._source = source;
            zoom._startTime = Time.time;
            zoom._duration = duration;
            zoom._amount = amount;
            return zoom;
        }

        public void End(NovaBurst source)
        {
            if (_source == source) _source = null;
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize || _source == null) return;

            // 원본 렌즈는 건드리지 않고 충전 중인 프레임의 카메라 상태에만 적용한다.
            float t = (Time.time - _startTime) / _duration;
            if (t < 1f)
                state.Lens.OrthographicSize *= 1f - Mathf.SmoothStep(0f, _amount, t);
        }
    }
}
