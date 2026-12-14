using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;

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

        [SerializeField] private Light2D flightLight;
        [SerializeField] private Material enemyLight;
        [SerializeField] private SoundClipSO impactSound;
        [SerializeField] private SoundClipSO flightSound;
        private bool _playFlyby;
        private SfxGroup _impactGroup;
        private SpriteRenderer _renderer;
        private Sprite _missileSprite;
        private Material _baseMaterial;
        private TrailRenderer _trail;
        private MissileTarget _target;
        private Vector2 _start;
        private Vector2 _control1;
        private Vector2 _control2;
        private Vector2 _aim;
        private float _lastTick;
        private float _elapsed;
        private bool _retarget;
        private bool _impact;
        private bool _finisher;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
            _missileSprite = _renderer.sprite;
            _baseMaterial = _renderer.sharedMaterial;
            _trail = gameObject.AddComponent<TrailRenderer>();
            _trail.sharedMaterial = _baseMaterial;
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
        }

        internal void Launch(MissileTarget target, Transform origin, Vector2 spread, bool finisher,
            Material lightMaterial = null, bool playFlyby = true, SfxGroup impactGroup = SfxGroup.None)
        {
            // 적과 같은 미사일 풀을 쓴다. 발사체에만 플레이어의 광원 머티리얼을 적용한다.
            _renderer.sharedMaterial = lightMaterial != null ? lightMaterial : (enemyLight != null ? enemyLight : _baseMaterial);
            _playFlyby = playFlyby;
            _impactGroup = impactGroup;
            _trail.startColor = lightMaterial != null ? new Color(.81f, .6f, 1f) : new Color(1f, .12f, .26f);
            _trail.endColor = new Color(_trail.startColor.r, 0f, _trail.startColor.b, 0f);
            if (flightLight != null)
            {
                flightLight.color = _trail.startColor;
                flightLight.pointLightOuterRadius = 1.65f;
                flightLight.intensity = 0.5f;
            }
            _target = target;
            _finisher = finisher;
            _lastTick = Time.time;
            _elapsed = 0f;
            _retarget = false;
            _aim = target.Center;
            _start = origin.position;

            // 양쪽 어깨에서 부채꼴로 펼친 뒤, 표적 옆을 돌아 들어간다.
            Vector2 toTarget = _aim - _start;
            Vector2 normal = Vector2.Perpendicular(toTarget.normalized);
            if (Vector2.Dot(normal, spread) < 0f)
                normal = -normal;
            _control1 = _start + spread;
            _control2 = _start + toTarget * 0.48f + spread * 0.45f + normal * 1.4f;

            transform.position = _start;
            transform.right = spread;
            transform.localScale = Vector3.one * 0.8f;
            // 풀에서 꺼낸 미사일의 이전 위치가 발사대와 이어지지 않도록 이동 후 초기화한다.
            _trail.Clear();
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

        internal bool Advance(int damage, ComboStatApplier combo, bool frozen = false)
        {
            float delta = Time.time - _lastTick;
            _lastTick = Time.time;
            if (_impact)
            {
                _elapsed += delta;
                if (_elapsed >= impactTime)
                    return false;

                int frame = Mathf.FloorToInt(_elapsed / impactTime * impactFrames.Length);
                _renderer.sprite = impactFrames[frame];
                return true;
            }

            if (!_target.IsAlive)
                return false;

            if (frozen)
            {
                _retarget = true;
                return true;
            }

            // 정지 중 표적이 움직여도 남은 비행 시간에 걸쳐 새 위치를 따라간다.
            _aim = _retarget
                ? Vector2.Lerp(_aim, _target.Center, delta / Mathf.Max(0.0001f, flightTime - _elapsed))
                : _target.Center;
            _elapsed += delta;
            float progress = Mathf.Clamp01(_elapsed / flightTime);
            if (_playFlyby && progress >= .42f && progress < 1f && flightSound != null)
            {
                _playFlyby = false;
                ServiceLocator.GetService<IAudioService>()?.PlaySfx(flightSound);
            }
            float t = FlightProgress(progress);
            float u = 1f - t;
            Vector2 position = u * u * u * _start
                             + 3f * u * u * t * _control1
                             + 3f * u * t * t * _control2
                             + t * t * t * _aim;
            Vector2 direction = position - (Vector2)transform.position;
            transform.position = position;
            if (direction.sqrMagnitude > 0.000001f)
                transform.right = direction;

            float dash = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.48f, 0.93f, progress));
            transform.localScale = new Vector3(0.8f + dash * 0.55f, 0.8f - dash * 0.12f, 1f);
            if (progress < 1f)
                return true;

            if (!_target.TryHit(damage, direction.normalized, combo))
                return false;

            if (impactSound != null) ServiceLocator.GetService<IAudioService>()?.PlaySfx(impactSound, group: _impactGroup);
            if (flightLight != null)
            {
                flightLight.pointLightOuterRadius = _finisher ? 4.2f : 3.1f;
                flightLight.intensity = 1.1f;
            }
            _impact = true;
            _elapsed = 0f;
            _trail.emitting = false;
            _renderer.sprite = impactFrames[0];
            transform.localScale = Vector3.one * (_finisher ? 2.45f : 1.85f);
            return true;
        }

        private void OnDisable()
        {
            _target = null;
            _renderer.sharedMaterial = _baseMaterial;
            _trail.emitting = false;
            _trail.Clear();
        }
    }
}
