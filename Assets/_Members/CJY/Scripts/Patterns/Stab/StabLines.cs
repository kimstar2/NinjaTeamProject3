using System.Collections;
using System.Collections.Generic;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Stab
{
    // 랜덤 선 긋기
    public class StabLines : StabPattern
    {
        [SerializeField] private int lineCount = 10;
        [SerializeField] private bool useCameraArena = true;
        [SerializeField] private Vector2 arenaSize = new(18f, 10f);
        [SerializeField] private float edgeInset = 0.5f;
        [SerializeField] private float thickness = 1.2f;
        [SerializeField] private float drawInterval = 0.12f;
        [SerializeField] private float explodeDelay = 2f;
        [SerializeField] private float hitWindup = 0.5f;
        [SerializeField] private int maxCross = 2;
        [SerializeField] private int tryCount = 30;
        [SerializeField] private float damageMulti = 1f;

        [Header("Sound")]
        [SerializeField] private SoundClipSO explodeSound;
        [SerializeField] private SoundClipSO drawSound;

        private readonly List<Vector2> _points = new();
        private readonly List<int> _crossCounts = new();
        private readonly List<PatternVisual> _lineVisuals = new();

        private Vector2 _min;
        private Vector2 _max;

        public override IEnumerator Play()
        {
            Transform target = Target;
            if (target == null) yield break;

            SetArena();
            _points.Clear();
            _crossCounts.Clear();
            _lineVisuals.Clear();

            int playerLine = Random.Range(0, lineCount);
            int side = Random.Range(0, 4);
            _points.Add(EdgePoint(side));

            for (int i = 0; i < lineCount; i++)
            {
                Vector2 from = _points[_points.Count - 1];
                Vector2 to = i == playerLine && target != null
                    ? ThroughTarget(from, target.position, ref side)
                    : NextPoint(from, ref side);

                AddLine(from, to);
                _lineVisuals.Add(ShowLine(from, to));
                PlaySfx(drawSound);
                yield return new WaitForSeconds(drawInterval);
            }

            yield return new WaitForSeconds(explodeDelay);

            Boss.RenderCompo.PlayAnim(BossAnim.PATTERN1);
            yield return WaitHit(hitWindup);

            Explode();
        }

        private void Explode()
        {
            ResetHits();
            int damage = Damage(damageMulti);
            PlaySfx(explodeSound);

            for (int i = 0; i < _lineVisuals.Count; i++)
            {
                Vector2 from = _points[i];
                Vector2 to = _points[i + 1];
                HitOnce(OverlapBox((from + to) * 0.5f, new Vector2(Vector2.Distance(from, to), thickness), Angle(to - from)), damage);
                HitVisual(_lineVisuals[i]);
            }
        }

        private PatternVisual ShowLine(Vector2 from, Vector2 to)
        {
            return ShowBox((from + to) * 0.5f, new Vector2(Vector2.Distance(from, to), thickness), Angle(to - from));
        }

        private void SetArena()
        {
            Camera cam = Camera.main;
            if (useCameraArena && cam != null)
            {
                _min = cam.ViewportToWorldPoint(Vector3.zero);
                _max = cam.ViewportToWorldPoint(Vector3.one);
            }
            else
            {
                _min = BossPos - arenaSize * 0.5f;
                _max = BossPos + arenaSize * 0.5f;
            }

            _min += Vector2.one * edgeInset;
            _max -= Vector2.one * edgeInset;
        }

        private Vector2 ThroughTarget(Vector2 from, Vector2 targetPos, ref int side)
        {
            Vector2 toTarget = targetPos - from;
            if (toTarget.sqrMagnitude < 0.01f) return NextPoint(from, ref side);

            if (!TryExitPoint(from, toTarget.normalized, out Vector2 to, out int exitSide))
                return NextPoint(from, ref side);

            side = exitSide;
            return to;
        }

        private Vector2 NextPoint(Vector2 from, ref int side)
        {
            Vector2 best = from;
            int bestSide = side;
            int bestScore = int.MaxValue;

            for (int i = 0; i < tryCount; i++)
            {
                int nextSide = (side + Random.Range(1, 4)) % 4;
                Vector2 to = EdgePoint(nextSide);
                if (Vector2.Distance(from, to) < MinLength()) continue;

                int score = CrossScore(from, to);
                if (score < bestScore)
                {
                    best = to;
                    bestSide = nextSide;
                    bestScore = score;
                }
                if (score <= maxCross) break;
            }

            if (bestScore == int.MaxValue)
            {
                bestSide = side ^ 1;
                best = EdgePoint(bestSide);
            }

            side = bestSide;
            return best;
        }

        private float MinLength() => Mathf.Min(_max.x - _min.x, _max.y - _min.y) * 0.5f;

        private int CrossScore(Vector2 from, Vector2 to)
        {
            int cross = 0;
            int worst = 0;
            for (int i = 0; i < _points.Count - 2; i++)
            {
                if (!Intersect(from, to, _points[i], _points[i + 1])) continue;
                cross++;
                worst = Mathf.Max(worst, _crossCounts[i] + 1);
            }
            return Mathf.Max(cross, worst);
        }

        private void AddLine(Vector2 from, Vector2 to)
        {
            int cross = 0;
            for (int i = 0; i < _points.Count - 2; i++)
            {
                if (!Intersect(from, to, _points[i], _points[i + 1])) continue;
                _crossCounts[i]++;
                cross++;
            }

            _crossCounts.Add(cross);
            _points.Add(to);
        }

        private Vector2 EdgePoint(int side)
        {
            return side switch
            {
                0 => new Vector2(_min.x, Random.Range(_min.y, _max.y)),
                1 => new Vector2(_max.x, Random.Range(_min.y, _max.y)),
                2 => new Vector2(Random.Range(_min.x, _max.x), _min.y),
                _ => new Vector2(Random.Range(_min.x, _max.x), _max.y)
            };
        }

        private bool TryExitPoint(Vector2 from, Vector2 dir, out Vector2 point, out int side)
        {
            float t = float.MaxValue;
            side = 0;

            if (dir.x < -0.0001f) Check((_min.x - from.x) / dir.x, 0, ref t, ref side);
            if (dir.x > 0.0001f) Check((_max.x - from.x) / dir.x, 1, ref t, ref side);
            if (dir.y < -0.0001f) Check((_min.y - from.y) / dir.y, 2, ref t, ref side);
            if (dir.y > 0.0001f) Check((_max.y - from.y) / dir.y, 3, ref t, ref side);

            point = from + dir * t;
            return t < float.MaxValue;
        }

        private static void Check(float value, int checkSide, ref float t, ref int side)
        {
            if (value <= 0.01f || value >= t) return;

            t = value;
            side = checkSide;
        }

        private static bool Intersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            float d1 = Cross(d - c, a - c);
            float d2 = Cross(d - c, b - c);
            float d3 = Cross(b - a, c - a);
            float d4 = Cross(b - a, d - a);
            return d1 * d2 < 0f && d3 * d4 < 0f;
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;
    }
}
