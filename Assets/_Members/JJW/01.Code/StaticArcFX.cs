using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Members.JJW._01.Code
{
    public sealed class StaticArcFX : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        [SerializeField] private SpriteRenderer burst;
        [SerializeField] private Light2D spill;
        [SerializeField] private Sprite[] frames;
        [SerializeField] private LineRenderer core;

        private const float FrameTime = 0.035f;
        private const float HopDelay = 0.03f;
        private const float LightWidth = 0.21f;
        private static readonly int LineRatio = Shader.PropertyToID("_LineRatio");
        private static readonly int CoreRatio = Shader.PropertyToID("_CoreRatio");
        private static readonly int PulseStart = Shader.PropertyToID("_PulseStart");
        private MaterialPropertyBlock _colors;
        private readonly Vector3[] _points = new Vector3[11];
        private Vector2 _start;
        private Vector2 _end;
        private float _startTime;
        private int _frame;

        public void ResetItem()
        {
            if (spill != null) spill.enabled = false;
            _frame = -1;
            burst.enabled = core.enabled = false;
        }

        public void Play(Vector2 from, Vector2 to, int hop)
        {
            ResetItem();
            _start = from;
            _end = to;
            _startTime = Time.time + hop * HopDelay;
            _colors ??= new MaterialPropertyBlock();
            _colors.Clear();
            _colors.SetFloat(PulseStart, _startTime);
            burst.SetPropertyBlock(_colors);
        }

        // 발사한 플레이어가 움직여도 적중 지점은 월드 좌표에 고정한다.
        public bool Tick()
        {
            int frame = Mathf.FloorToInt((Time.time - _startTime) / FrameTime);
            if (frame >= frames.Length) return false;
            if (frame < 0) return true;

            transform.SetPositionAndRotation(_end, Quaternion.identity);
            if (frame == _frame) return true;
            _frame = frame;
            if (spill != null) spill.enabled = frame < 3;
            burst.enabled = true;
            burst.sprite = frames[frame];

            bool connected = frame < 4 && (_end - _start).sqrMagnitude > 0.01f;
            core.enabled = connected;
            if (connected) DrawArc(frame);
            return true;
        }

        private void DrawArc(int frame)
        {
            Vector2 delta = _end - _start;
            Vector2 normal = Vector2.Perpendicular(delta.normalized);
            float amplitude = Mathf.Min(0.34f, delta.magnitude * 0.097f);
            float phase = frame * 2.1f + _start.x * 3f + _start.y;
            _points[0] = _start;
            _points[_points.Length - 1] = _end;

            // 각 구간을 번갈아 꺾는다. 게임 전체의 난수 상태는 바꾸지 않는다.
            for (int i = 1; i < _points.Length - 1; i++)
            {
                float t = (i + (i % 2 == 0 ? -0.18f : 0.18f)) / (_points.Length - 1);
                float offset = Mathf.Sin(i * 1.82f + phase) * 0.7f + Mathf.Sin(i * 3.1f - phase) * 0.4f;
                _points[i] = _start + delta * t + normal * (offset * amplitude);
            }

            core.numCornerVertices = 0;
            core.positionCount = _points.Length;
            core.SetPositions(_points);

            // 마지막 프레임은 가늘게 남겨 불빛과 함께 사라지게 한다.
            float centerWidth = frame == 1 ? 0.085f : frame == 3 ? 0.025f : 0.045f;
            float width = centerWidth + (frame < 3 ? 0.085f : 0.03f);
            // 갈라지는 잔가지와 그 주변의 빛은 같은 선의 여백에 그린다.
            core.widthMultiplier = width + 2f * Mathf.Min(LightWidth, delta.magnitude * 0.06f);
            _colors.SetFloat(LineRatio, width / core.widthMultiplier);
            _colors.SetFloat(CoreRatio, centerWidth / width);
            core.SetPropertyBlock(_colors);
        }
    }
}
