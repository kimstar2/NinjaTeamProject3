using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Utils.Cam
{
    public class CineCamUtils : MonoBehaviour
    {
        [SerializeField] private TweenMotion tweenMotion;
        private CinemachineCamera _cineCam;
        private Tween _lensTween;

        private void Awake()
        {
            _cineCam = Camera.main!.GetComponent<InGameCamera>().CinemachineCamera;
        }

        public void SetLens(float lens)
        {
            _lensTween?.Kill();
            _lensTween = DOTween.To(() => _cineCam.Lens.OrthographicSize, x => _cineCam.Lens.OrthographicSize = x, lens, tweenMotion.dur).SetEase(tweenMotion.ease);
        }
    }
}