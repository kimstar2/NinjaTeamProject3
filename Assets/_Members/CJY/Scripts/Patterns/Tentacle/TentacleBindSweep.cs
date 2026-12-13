using System.Collections;
using _Members.CJY.Scripts.Visual;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    // 패턴3
    public class TentacleBindSweep : BossPattern
    {
        [SerializeField] private int count = 3;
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
            Transform target = Target;

            for (int i = 0; i < count; i++)
            {
                Boss.RenderCompo.PlayAnim(BossAnim.PATTERN3);

                Vector2 start = BossPos;
                Vector2 dir = target != null ? ((Vector2)target.position - start).normalized : Vector2.down;
                if (dir == Vector2.zero) dir = Vector2.down;
                Vector2 perp = new(-dir.y, dir.x);

                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                PatternVisual visual = ShowBox(start + dir * (distance * 0.5f), new Vector2(distance, width), angle);

                bool judged = false;
                float prevAlong = 0f;
                float t = 0f;

                while (t < sweepTime)
                {
                    t += Time.deltaTime;
                    float along = Mathf.Lerp(0f, distance, t / sweepTime);

                    if (!judged && target != null)
                    {
                        Vector2 rel = (Vector2)target.position - start;
                        float targetAlong = Vector2.Dot(rel, dir);
                        float targetAcross = Vector2.Dot(rel, perp);

                        if (Mathf.Abs(targetAcross) <= width * 0.5f &&
                            targetAlong > prevAlong && targetAlong <= along)
                        {
                            judged = true;
                            if (_targetSpeed > moveThreshold)
                                ApplyStun(target, stunTime);
                        }
                    }

                    prevAlong = along;
                    yield return null;
                }

                HitVisual(visual);
                yield return new WaitForSeconds(interval);
            }
        }
    }
}
