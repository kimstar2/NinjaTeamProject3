using System;
using DG.Tweening;
using UnityEngine;

namespace _Members.PJH._01.Script.Skill
{
    public class RangeWarning : MonoBehaviour
    {
        private Tween _colorTween;
        private SpriteRenderer spriteRenderer;


        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void PlayColor(Color from, Color to, float duration)
        {
            _colorTween?.Kill();
            spriteRenderer.color = from;
            _colorTween = spriteRenderer.
                DOColor(to, duration)
                .SetEase(Ease.Linear);
        }

        public void SetActiveTrue()
        {
            gameObject.SetActive(true);
        }

        public void SetActiveFalse()
        {
            gameObject.SetActive(false);
        }
    }
}