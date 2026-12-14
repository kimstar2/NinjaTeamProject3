using _Members.KJY._01.Scripts.Utils;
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
            var motion = new TweenMotion { dur = duration, ease = Ease.Linear };
            spriteRenderer.color = from;
            _colorTween = spriteRenderer.
                DOColor(to, motion.dur)
                .SetEase(motion.ease)
                .SetLink(gameObject);
        }

        private void OnDisable()
        {
            _colorTween?.Kill();
            _colorTween = null;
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