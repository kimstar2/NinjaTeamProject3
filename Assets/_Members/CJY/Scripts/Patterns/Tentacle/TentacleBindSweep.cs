using System.Collections;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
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

        [Header("Sound")]
        [SerializeField] private SoundClipSO sweepSound;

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
                PlaySfx(sweepSound);

                Vector2 start = BossPos;
                PatternVisual visual = ShowBox(start, new Vector2(width, 0f), 0f);

                bool judged = false;
                float prevDrop = 0f;
                float t = 0f;

                while (t < sweepTime)
                {
                    t += Time.deltaTime;
                    float drop = Mathf.Lerp(0f, distance, t / sweepTime);

                    if (visual != null)
                    {
                        visual.SetCenter(start + Vector2.down * (drop * 0.5f));
                        visual.SetSize(new Vector2(width, drop));
                    }

                    if (!judged && target != null)
                    {
                        Vector2 rel = (Vector2)target.position - start;
                        float targetDrop = -rel.y;

                        if (Mathf.Abs(rel.x) <= width * 0.5f &&
                            targetDrop > prevDrop && targetDrop <= drop)
                        {
                            judged = true;
                            if (_targetSpeed > moveThreshold)
                                ApplyStun(target, stunTime);
                        }
                    }

                    prevDrop = drop;
                    yield return null;
                }

                HitVisual(visual);
                yield return new WaitForSeconds(interval);
            }
        }
    }
}
