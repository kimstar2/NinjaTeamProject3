using System.Collections;
using System.Collections.Generic;
using _Members.CJY.Scripts.Visual;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Stab
{
    // 랜덤 선 긋기
    public class StabLines : StabPattern
    {
        [SerializeField] private int lineCount = 10;
        [SerializeField] private Vector2 arenaSize = new(18f, 10f);
        [SerializeField] private float minLength = 3f;
        [SerializeField] private float maxLength = 7f;
        [SerializeField] private float thickness = 0.6f;
        [SerializeField] private float drawInterval = 0.15f;
        [SerializeField] private float explodeDelay = 2f;
        [SerializeField] private int maxCross = 2;
        [SerializeField] private int tryCount = 20;
        [SerializeField] private float damageMulti = 1f;

        private readonly List<Vector2> _points = new();
        private readonly List<int> _crossCounts = new();
        private readonly List<PatternVisual> _lineVisuals = new();

        public override IEnumerator Play()
        {
            Transform target = Target;
            if (target == null) yield break;

            Vector2 arenaCenter = BossPos;
            _points.Clear();
            _crossCounts.Clear();
            _lineVisuals.Clear();

            Boss.RenderCompo.PlayAnim(BossAnim.PATTERN1);

            int playerLine = Random.Range(0, lineCount);
            _points.Add(RandomPoint(arenaCenter));

            for (int i = 0; i < lineCount; i++)
            {
                Vector2 from = _points[_points.Count - 1];
                Vector2 to = i == playerLine && target != null
                    ? ThroughTarget(from, target.position, arenaCenter)
                    : NextPoint(from, arenaCenter);

                AddLine(from, to);
                _lineVisuals.Add(ShowBox((from + to) * 0.5f, new Vector2(Vector2.Distance(from, to), thickness), Angle(to - from)));
                yield return new WaitForSeconds(drawInterval);
            }

            yield return new WaitForSeconds(explodeDelay);

            ResetHits();
            int damage = Damage(damageMulti);
            for (int i = 0; i < lineCount; i++)
            {
                Vector2 from = _points[i];
                Vector2 to = _points[i + 1];
                HitOnce(OverlapBox((from + to) * 0.5f, new Vector2(Vector2.Distance(from, to), thickness), Angle(to - from)), damage);
                HitVisual(_lineVisuals[i]);
            }
        }

        private Vector2 ThroughTarget(Vector2 from, Vector2 targetPos, Vector2 arenaCenter)
        {
            Vector2 toTarget = targetPos - from;
            Vector2 dir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : Random.insideUnitCircle.normalized;
            return ClampArena(targetPos + dir * Random.Range(1f, minLength), arenaCenter);
        }

        private Vector2 NextPoint(Vector2 from, Vector2 arenaCenter)
        {
            Vector2 best = from;
            for (int i = 0; i < tryCount; i++)
            {
                Vector2 to = ClampArena(from + Random.insideUnitCircle.normalized * Random.Range(minLength, maxLength), arenaCenter);
                best = to;
                if (CanAdd(from, to)) break;
            }
            return best;
        }

        private bool CanAdd(Vector2 from, Vector2 to)
        {
            if (Vector2.Distance(from, to) < minLength * 0.5f) return false;

            int cross = 0;
            for (int i = 0; i < _points.Count - 2; i++)
            {
                if (!Intersect(from, to, _points[i], _points[i + 1])) continue;
                if (_crossCounts[i] >= maxCross) return false;
                cross++;
            }
            return cross <= maxCross;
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

        private Vector2 RandomPoint(Vector2 arenaCenter)
        {
            Vector2 half = arenaSize * 0.5f;
            return arenaCenter + new Vector2(Random.Range(-half.x, half.x), Random.Range(-half.y, half.y));
        }

        private Vector2 ClampArena(Vector2 pos, Vector2 arenaCenter)
        {
            Vector2 half = arenaSize * 0.5f;
            return new Vector2(
                Mathf.Clamp(pos.x, arenaCenter.x - half.x, arenaCenter.x + half.x),
                Mathf.Clamp(pos.y, arenaCenter.y - half.y, arenaCenter.y + half.y));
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
