using System;
using _Members.KJY._01.Scripts.Utils;
using Coffee.UIEffects;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _Members.KJY._01.Scripts.UI
{
    public class UIEffectNoiseRandomSpeed : MonoBehaviour
    {
        [SerializeField] private float multi;
        [SerializeField] private UIEffect targetUIEffect;
        [SerializeField] private TweenMotion lerpMotion;
        private Tween _lerpTween;

        private void Awake()
        {
            RandomNoiseAsync().Forget();
        }

        private async UniTask RandomNoiseAsync()
        {
            while (true)
            {
                if (destroyCancellationToken.IsCancellationRequested) 
                    break;

                Vector2 newSpeed = new Vector2(Random.Range(-1,1f), Random.Range(-1,1f)) * multi;
                _lerpTween = DOTween.To(() => targetUIEffect.transitionTextureSpeed,
                    x => targetUIEffect.transitionTextureSpeed = x,newSpeed, lerpMotion.dur).SetEase(lerpMotion.ease);
                await _lerpTween;
            }
        }
    }
}