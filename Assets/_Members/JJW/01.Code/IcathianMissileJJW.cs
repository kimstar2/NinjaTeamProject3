using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class IcathianMissileJJW : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO Item { get; private set; }
        [SerializeField] private Sprite[] impactFrames;
        [SerializeField, Min(0.01f)] private float flightTime = 0.45f;
        [SerializeField, Min(0.01f)] private float impactTime = 0.17f;
        public GameObject GameObject => gameObject;

        private SpriteRenderer _renderer;
        private Sprite _missileSprite;
        private TrailRenderer _trail;
        private MissileTarget _target;
        private Vector2 _start;
        private Vector2 _control1;
        private Vector2 _control2;
        private float _startTime;
        private bool _impact;
        private bool _finisher;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _missileSprite = _renderer.sprite;
            _trail = gameObject.AddComponent<TrailRenderer>();
            _trail.sharedMaterial = _renderer.sharedMaterial;
            _trail.sortingOrder = _renderer.sortingOrder - 1;
            _trail.time = 0.115f;
            _trail.minVertexDistance = 0.03f;
            _trail.startWidth = 0.18f;
            _trail.endWidth = 0f;
            _trail.numCornerVertices = 2;
            _trail.colorGradient = new Gradient
            {
                colorKeys = new[]
                {
                    new GradientColorKey(new Color32(255, 246, 255, 255), 0f),
                    new GradientColorKey(new Color32(193, 138, 255, 255), 0.32f),
                    new GradientColorKey(new Color32(129, 71, 246, 255), 1f)
                },
                alphaKeys = new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0.75f, 0.45f),
                    new GradientAlphaKey(0f, 1f)
                }
            };
            _trail.emitting = false;
        }

        public void ResetItem()
        {
            _renderer.sprite = _missileSprite;
            _impact = false;
            _trail.emitting = false;
            _trail.Clear();
        }

        internal void Launch(MissileTarget target, Transform origin, Vector2 spread, bool finisher)
        {
            _target = target;
            _finisher = finisher;
            _startTime = Time.time;
            _start = origin.position;

            // 양쪽 어깨에서 부채꼴로 펼친 뒤, 표적 옆을 돌아 들어간다.
            Vector2 toTarget = target.Center - _start;
            Vector2 normal = Vector2.Perpendicular(toTarget.normalized);
            if (Vector2.Dot(normal, spread) < 0f)
                normal = -normal;
            _control1 = _start + spread;
            _control2 = _start + toTarget * 0.48f + spread * 0.45f + normal * 1.4f;

            transform.position = _start;
            transform.right = spread;
            transform.localScale = Vector3.one * 0.8f;
            _trail.emitting = true;
        }

        // 발사 직후 빠르게 펼치고 선회할 때 감속한 뒤 종점까지 다시 가속한다.
        private static float FlightProgress(float time)
        {
            float remaining = 1f - time;
            float launch = 1f - Mathf.Pow(remaining, 5f);
            float dash = time * time * time;
            return 0.36f * launch + 0.64f * dash;
        }

        internal bool Advance(int damage, ComboStatApplier combo, out bool landed)
        {
            landed = false;
            float elapsed = Time.time - _startTime;
            if (_impact)
            {
                if (elapsed >= impactTime)
                    return false;

                int frame = Mathf.FloorToInt(elapsed / impactTime * impactFrames.Length);
                _renderer.sprite = impactFrames[frame];
                return true;
            }

            if (!_target.IsAlive)
                return false;

            float progress = Mathf.Clamp01(elapsed / flightTime);
            float t = FlightProgress(progress);
            float u = 1f - t;
            Vector2 position = u * u * u * _start
                             + 3f * u * u * t * _control1
                             + 3f * u * t * t * _control2
                             + t * t * t * _target.Center;
            Vector2 direction = position - (Vector2)transform.position;
            transform.position = position;
            if (direction.sqrMagnitude > 0.000001f)
                transform.right = direction;

            float dash = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.48f, 0.93f, progress));
            transform.localScale = new Vector3(0.8f + dash * 0.55f, 0.8f - dash * 0.12f, 1f);
            if (progress < 1f)
                return true;

            landed = _target.TryHit(damage, direction.normalized, combo);
            if (!landed)
                return false;

            _impact = true;
            _startTime = Time.time;
            _trail.emitting = false;
            _renderer.sprite = impactFrames[0];
            transform.localScale = Vector3.one * (_finisher ? 2.45f : 1.85f);
            return true;
        }

        private void OnDisable()
        {
            _target = null;
            _trail.emitting = false;
            _trail.Clear();
        }
    }
}
