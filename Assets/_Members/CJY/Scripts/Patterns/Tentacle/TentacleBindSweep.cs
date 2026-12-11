using System.Collections;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    // 패턴3
    public class TentacleBindSweep : BossPattern
    {
        [SerializeField] private Color bindColor = new(0.2f, 0.5f, 1f, 0.7f);
        [SerializeField] private int count = 3;
        [SerializeField] private float windup = 0.5f;
        [SerializeField] private float width = 14f;
        [SerializeField] private float distance = 9f;
        [SerializeField] private float sweepTime = 0.5f;
        [SerializeField] private float interval = 0.4f;
        [SerializeField] private float moveThreshold = 0.5f;
        [SerializeField] private float stunTime = 2f;

        private Transform _lastTarget;
        private Vector2 _lastTargetPos;
        private float _targetSpeed;

        private void Update()
        {
            if (Boss == null || Target == null || Time.deltaTime <= 0f)
            {
                _targetSpeed = 0f;
                _lastTarget = null;
                return;
            }

            Vector2 pos = Target.position;
            _targetSpeed = Target == _lastTarget ? (pos - _lastTargetPos).magnitude / Time.deltaTime : 0f;
            _lastTarget = Target;
            _lastTargetPos = pos;
        }

        public override IEnumerator Play()
        {
            Boss.PlayAnim("Pattern3");

            for (int i = 0; i < count; i++)
            {
                Vector2 start = BossPos;
                Vector2 dir = Target != null ? ((Vector2)Target.position - start).normalized : Vector2.down;
                if (dir == Vector2.zero) dir = Vector2.down;
                Vector2 perp = new(-dir.y, dir.x);
                float dirAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

                Vector2 areaCenter = start + dir * (distance * 0.5f);
                SpriteRenderer area = Track(BossTelegraph.Box(areaCenter, new Vector2(distance, width), dirAngle, warnColor));
                yield return new WaitForSeconds(windup);

                SpriteRenderer bar = Track(BossTelegraph.Box(start, new Vector2(width, 0.25f), dirAngle + 90f, bindColor));

                bool judged = false;
                float prevAlong = 0f;
                float t = 0f;

                while (t < sweepTime)
                {
                    t += Time.deltaTime;
                    float along = Mathf.Lerp(0f, distance, t / sweepTime);
                    bar.transform.position = start + dir * along;

                    if (!judged && Target != null)
                    {
                        Vector2 rel = (Vector2)Target.position - start;
                        float targetAlong = Vector2.Dot(rel, dir);
                        float targetAcross = Vector2.Dot(rel, perp);

                        if (Mathf.Abs(targetAcross) <= width * 0.5f &&
                            targetAlong > prevAlong && targetAlong <= along)
                        {
                            judged = true;
                            if (_targetSpeed > moveThreshold)
                                ApplyStun(Target, stunTime);
                        }
                    }

                    prevAlong = along;
                    yield return null;
                }

                Untrack(bar);
                Untrack(area);
                yield return new WaitForSeconds(interval);
            }
        }
    }
}
