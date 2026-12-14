using Cysharp.Threading.Tasks;
using DG.Tweening;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.KDH.Scripts.UI
{
    public class FadeInOutUI : MonoBehaviour
    {
        private const int FadeInValue = 1;
        private const int FadeOutValue = 0;
        private static Image s_image;
        private static GameObject s_fadeInOutGO;
        private static float s_fadeInTime, s_fadeOutTime;
        
        [Header("Components")]
        [SerializeField] private GameObject fadeInOutGO;

        [Header("Settings")]
        [SerializeField, Range(0, 3f)] private float fadeInTime;
        [SerializeField, Range(0, 3f)] private float fadeOutTime;

        private void Awake()
        {
            s_fadeInOutGO = fadeInOutGO;
            s_image = s_fadeInOutGO.GetComponent<Image>();
            s_fadeInTime = fadeInTime;
            s_fadeOutTime = fadeOutTime;
        }

        private void Start()
        {
            if (s_image.gameObject.activeSelf)
            {
                s_image.gameObject.SetActive(false);
            }
        }

        public static async UniTask FadeIn(CancellationToken token)
        {
            s_image.gameObject.SetActive(true);
            s_image.color = new Color(0, 0, 0, 0);
            await s_image.DOFade(FadeInValue, s_fadeInTime).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, cancellationToken: token);
        }

        public static async UniTask FadeOut(CancellationToken token)
        {
            try
            {
                await s_image.DOFade(FadeOutValue, s_fadeOutTime).ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, cancellationToken: token);
                s_image.gameObject.SetActive(false);
            }
            catch (OperationCanceledException)
            {
                if (s_image == null) return;

                s_image.gameObject.SetActive(false);
            }
        }
    }
}
