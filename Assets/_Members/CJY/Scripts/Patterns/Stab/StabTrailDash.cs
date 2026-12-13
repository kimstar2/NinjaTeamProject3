using System.Collections;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Stab
{
    // 2p: 흔적 돌진
    public class StabTrailDash : StabDash
    {
        [SerializeField] private float trailWidth = 1.5f;
        [SerializeField] private float explodeDelay = 1.5f;
        [SerializeField] private float explodeMulti = 1.5f;

        [Header("Sound")]
        [SerializeField] private SoundClipSO explodeSound;

        protected override BossAnim Anim => BossAnim.PATTERN3;

        protected override IEnumerator AfterDash(Vector2 start, Vector2 dir, float length)
        {
            if (length <= 0.01f) yield break;

            Vector2 center = start + dir * (length * 0.5f);
            Vector2 size = new(length, trailWidth);
            float angle = Angle(dir);

            PatternVisual visual = ShowBox(center, size, angle);
            yield return new WaitForSeconds(explodeDelay);

            HitBox(center, size, angle, Damage(explodeMulti));
            PlaySfx(explodeSound);
            HitVisual(visual);
        }
    }
}
