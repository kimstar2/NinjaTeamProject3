using System.Collections;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    // 패턴4 
    public class TentacleDashCombo : BossPattern
    {
        [SerializeField] private float dashWindup = 0.6f;
        [SerializeField] private float dashSpeed = 18f;
        [SerializeField] private float dashMaxDistance = 10f;
        [SerializeField] private float dashWidth = 1.5f;
        [SerializeField] private float spinRadius = 3f;
        [SerializeField] private float spinWindup = 0.35f;
        [SerializeField] private float knockbackPower = 14f;
        [SerializeField] private float stepDelay = 0.3f;

        public override IEnumerator Play()
        {
            yield return DashRoutine("Pattern4_Dash", false);
            yield return new WaitForSeconds(stepDelay);

            Boss.PlayAnim("Pattern4_Spin");
            SpriteRenderer warn = Track(BossTelegraph.Circle(BossPos, spinRadius, warnColor));
            yield return new WaitForSeconds(spinWindup);
            Untrack(warn);

            Vector2 center = BossPos;
            HitCircle(center, spinRadius, Damage());
            yield return Flash(BossTelegraph.Circle(center, spinRadius, hitColor));
            yield return new WaitForSeconds(stepDelay);

            yield return DashRoutine("Pattern4_Push", true);
        }

        private IEnumerator DashRoutine(string anim, bool knockback)
        {
            if (Target == null) yield break;

            Vector2 start = BossPos;
            Vector2 toTarget = (Vector2)Target.position - start;
            float dist = Mathf.Min(toTarget.magnitude + 1f, dashMaxDistance);
            Vector2 dir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : Vector2.right;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            Boss.RenderCompo.Flip(Target.position);
            Boss.PlayAnim(anim);

            SpriteRenderer warn = Track(BossTelegraph.Box(start + dir * (dist * 0.5f),
                new Vector2(dist, dashWidth), angle, warnColor));
            yield return new WaitForSeconds(dashWindup);
            Untrack(warn);

            ResetHits();
            Boss.MoveCompo.Move(dir, dashSpeed);

            float maxTime = dist / dashSpeed + 0.25f;
            float t = 0f;
            while (t < maxTime && Vector2.Distance(start, BossPos) < dist)
            {
                t += Time.deltaTime;

                BaseOverlap overlap = OverlapCircle(BossPos, dashWidth * 0.5f);
                for (int i = 0; i < overlap.Count; i++)
                {
                    Collider2D hit = overlap.Result[i];
                    if (!FirstHit(hit)) continue;

                    ApplyDamage(hit, Damage());
                    if (knockback) ApplyKnockback(hit, dir * knockbackPower);
                }

                yield return null;
            }

            Boss.MoveCompo.StopMove();
        }
    }
}
