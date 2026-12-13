using System.Collections;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Stab
{
    // 찌르기 돌진
    public class StabDash : StabPattern
    {
        [SerializeField] private float windup = 2f;
        [SerializeField] private float dashSpeed = 25f;
        [SerializeField] private float maxDistance = 30f;
        [SerializeField] private float width = 1.5f;
        [SerializeField] private float damageMulti = 1f;

        [Header("Sound")]
        [SerializeField] private SoundClipSO dashSound;

        protected virtual BossAnim Anim => BossAnim.ATTACK;

        public override IEnumerator Play()
        {
            Transform target = Target;
            if (target == null) yield break;

            Vector2 start = BossPos;
            Vector2 dir = Vector2.right;
            float length = maxDistance;
            PatternVisual visual = ShowBox(start, Vector2.zero, 0f);

            float t = 0f;
            while (t < windup)
            {
                t += Time.deltaTime;

                if (target != null)
                {
                    Vector2 toTarget = (Vector2)target.position - start;
                    if (toTarget.sqrMagnitude > 0.001f) dir = toTarget.normalized;
                    Boss.RenderCompo.Flip(target.position);
                }

                length = WallDistance(start, dir, maxDistance);
                if (visual != null)
                    visual.Show(start + dir * (length * 0.5f), new Vector2(length, width), Angle(dir), null);

                yield return null;
            }

            Boss.RenderCompo.PlayAnim(Anim);
            PlaySfx(dashSound);
            yield return DashRoutine(dir, length, dashSpeed, width, Damage(damageMulti));
            HitVisual(visual);

            yield return AfterDash(start, dir, Vector2.Distance(start, BossPos));
        }

        protected virtual IEnumerator AfterDash(Vector2 start, Vector2 dir, float length)
        {
            yield break;
        }
    }
}
