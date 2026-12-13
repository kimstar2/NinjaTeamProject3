using System.Collections;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    // 패턴4
    public class TentacleDashCombo : BossPattern
    {
        [SerializeField] private float dashSpeed = 18f;
        [SerializeField] private float dashMaxDistance = 10f;
        [SerializeField] private float dashWidth = 1.5f;
        [SerializeField] private float spinRadius = 3f;
        [SerializeField] private float knockbackPower = 14f;
        [SerializeField] private float stepDelay = 0.3f;

        [Header("Sound")]
        [SerializeField] private SoundClipSO spinSound;
        [SerializeField] private SoundClipSO dashSound;

        public override IEnumerator Play()
        {
            Transform target = Target;
            if (target == null) yield break;

            ClearHitSignal();
            Boss.RenderCompo.PlayAnim(BossAnim.PATTERN4);

            yield return DashRoutine(target, false);

            Vector2 spinCenter = BossPos;
            PatternVisual spinVisual = ShowCircle(spinCenter, spinRadius);
            yield return WaitHit(stepDelay, false);

            HitCircle(spinCenter, spinRadius, Damage());
            PlaySfx(spinSound);
            HitVisual(spinVisual);

            yield return DashRoutine(target, true);
        }

        private IEnumerator DashRoutine(Transform target, bool knockback)
        {
            if (target == null) yield break;

            Vector2 start = BossPos;
            Vector2 toTarget = (Vector2)target.position - start;
            float dist = Mathf.Min(toTarget.magnitude + 1f, dashMaxDistance);
            Vector2 dir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : Vector2.right;

            Boss.RenderCompo.Flip(target.position);

            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            PatternVisual visual = ShowBox(start + dir * (dist * 0.5f), new Vector2(dist, dashWidth), angle);

            ResetHits();
            Boss.MoveCompo.Move(dir, dashSpeed);
            PlaySfx(dashSound);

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
            HitVisual(visual);
        }
    }
}
