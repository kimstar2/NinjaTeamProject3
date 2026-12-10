using System.Collections;
using UnityEngine;

namespace _Members.CJY.Scripts.Feedback
{
    public class BlinkFeedback : AbstractFeedback
    {
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private float blinkDuration = 0.1f;
        [SerializeField, Range(0f, 1f)] private float blinkValue = 0.6f;

        private static readonly int BlinkHash = Shader.PropertyToID("_BlinkValue");

        private MaterialPropertyBlock _mpb;
        private WaitForSeconds _wait;
        private Coroutine _blinkRoutine;

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            _wait = new WaitForSeconds(blinkDuration);
        }

        public override void CreateFeedback()
        {
            FinishFeedback();
            _blinkRoutine = StartCoroutine(BlinkRoutine());
        }

        public override void FinishFeedback()
        {
            if (_blinkRoutine != null)
            {
                StopCoroutine(_blinkRoutine);
                _blinkRoutine = null;
            }
            SetBlink(0f);
        }

        private IEnumerator BlinkRoutine()
        {
            SetBlink(blinkValue);
            yield return _wait;
            SetBlink(0f);
            _blinkRoutine = null;
        }

        private void SetBlink(float value)
        {
            if (targetRenderer == null) return;
            targetRenderer.GetPropertyBlock(_mpb);
            _mpb.SetFloat(BlinkHash, value);
            targetRenderer.SetPropertyBlock(_mpb);
        }
    }
}
