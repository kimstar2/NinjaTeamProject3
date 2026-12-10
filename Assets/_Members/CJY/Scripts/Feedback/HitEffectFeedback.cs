using System.Collections;
using UnityEngine;

namespace _Members.CJY.Scripts.Feedback
{
    public class HitEffectFeedback : AbstractFeedback
    {
        [SerializeField] private Sprite[] frames;
        [SerializeField] private float frameRate = 24f;
        [SerializeField] private float randomOffset = 0.4f;
        [SerializeField] private float scale = 1f;
        [SerializeField] private int sortingOrder = 60;

        private SpriteRenderer _renderer;
        private WaitForSeconds _wait;
        private Coroutine _playRoutine;

        private void Awake()
        {
            GameObject go = new GameObject("HitEffect");
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.one * scale;

            _renderer = go.AddComponent<SpriteRenderer>();
            _renderer.sortingOrder = sortingOrder;
            _renderer.enabled = false;

            _wait = new WaitForSeconds(1f / frameRate);
        }

        public override void CreateFeedback()
        {
            if (frames == null || frames.Length == 0) return;

            FinishFeedback();
            _renderer.transform.position = (Vector2)transform.position + Random.insideUnitCircle * randomOffset;
            _playRoutine = StartCoroutine(PlayRoutine());
        }

        public override void FinishFeedback()
        {
            if (_playRoutine != null)
            {
                StopCoroutine(_playRoutine);
                _playRoutine = null;
            }
            if (_renderer != null) _renderer.enabled = false;
        }

        private IEnumerator PlayRoutine()
        {
            _renderer.enabled = true;
            foreach (Sprite frame in frames)
            {
                _renderer.sprite = frame;
                yield return _wait;
            }
            _renderer.enabled = false;
            _playRoutine = null;
        }
    }
}
