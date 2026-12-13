using _Members.KJY._01.Scripts.Utils.Cam;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [DisallowMultipleComponent]
    public sealed class NovaBurstZoom : CinemachineExtension
    {
        private const float RecoveryTime = 0.16f;
        private NovaBurst _source;
        private bool _recovering;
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
            zoom._recovering = false;
            zoom._startTime = Time.time;
            zoom._duration = duration;
            zoom._amount = amount;
            return zoom;
        }

        public void End(NovaBurst source, bool detonated)
        {
            if (_source != source) return;
            if (!detonated)
            {
                _source = null;
                return;
            }
            _startTime = Time.time;
            _recovering = true;
        }

        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam,
            CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize || _source == null) return;

            // 폭발 직후에만 부드럽게 복귀한다. 장착 해제 시에는 즉시 원래 렌즈를 사용한다.
            float t = (Time.time - _startTime) / (_recovering ? RecoveryTime : _duration);
            if (_recovering && t >= 1f)
            {
                _source = null;
                return;
            }
            state.Lens.OrthographicSize *= 1f - Mathf.SmoothStep(0f, _amount, _recovering ? 1f - t : t);
        }
    }
}
