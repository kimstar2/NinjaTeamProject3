using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.CJY.Scripts.Visual
{
    public class PatternVisual : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color warnColor;
        [SerializeField] private Color hitColor;
        [SerializeField] private float hitTime = 0.15f;

        private Sprite _defaultSprite;
        private Vector2 _size;
        private float _hitStartTime;
        private bool _isHit;
        private bool _isActive;

        private void Awake()
        {
            _defaultSprite = spriteRenderer.sprite;
        }

        public void ResetItem()
        {
            spriteRenderer.sprite = _defaultSprite;
            spriteRenderer.color = warnColor;
            _isHit = false;
            _isActive = true;
        }

        public void Show(Vector2 center, Vector2 size, float angle, Sprite sprite)
        {
            if (sprite != null) spriteRenderer.sprite = sprite;

            _size = size;
            transform.SetPositionAndRotation(center, Quaternion.Euler(0f, 0f, angle));
            ApplySize();
        }

        public void SetCenter(Vector2 center)
        {
            transform.position = center;
        }

        public void SetSize(Vector2 size)
        {
            _size = size;
            ApplySize();
        }

        public void Hit()
        {
            if (!_isActive) return;

            _isHit = true;
            _hitStartTime = Time.time;
            spriteRenderer.color = hitColor;
        }

        public void Release()
        {
            if (!_isActive) return;

            _isActive = false;
            ServiceLocator.GetService<IPoolingService>()?.Push(this);
        }

        private void Update()
        {
            if (!_isHit) return;

            float t = (Time.time - _hitStartTime) / hitTime;
            if (t >= 1f)
            {
                Release();
                return;
            }

            Color color = hitColor;
            color.a = Mathf.Lerp(hitColor.a, 0f, t);
            spriteRenderer.color = color;
        }

        private void ApplySize()
        {
            Vector2 spriteSize = spriteRenderer.sprite != null ? (Vector2)spriteRenderer.sprite.bounds.size : Vector2.one;
            Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;

            transform.localScale = new Vector3(
                _size.x / (spriteSize.x * parentScale.x),
                _size.y / (spriteSize.y * parentScale.y),
                1f);
        }
    }
}
