using System.Collections;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    public class TentacleHomingVine : BossPattern
    {
        [SerializeField] private float windup = 0.8f;
        [SerializeField] private float crossSpeed = 5f;
        [SerializeField] private float maxDistance = 12f;
        [SerializeField] private float bindSize = 1.6f;
        [SerializeField] private float stunTime = 3f;
        [SerializeField] private float holdTime = 0.6f;

        [Header("Sound")]
        [SerializeField] private SoundClipSO bindSound;

        private const float DiamondAngle = 45f;

        public override IEnumerator Play()
        {
            Transform target = Target;
            if (target == null) yield break;

            Boss.RenderCompo.PlayAnim(BossAnim.PATTERN2);

            Vector2 cross = ClampCross(target.position);
            Vector2 size = Vector2.one * bindSize;
            PatternVisual visual = ShowBox(cross, size, DiamondAngle);

            float t = 0f;
            while (t < windup)
            {
                t += Time.deltaTime;
                cross = FollowTarget(cross, target);
                if (visual != null) visual.SetCenter(cross);
                yield return null;
            }

            BaseOverlap overlap = OverlapBox(cross, size, DiamondAngle);
            PlaySfx(bindSound);
            HitVisual(visual);
            if (overlap.Count > 0)
            {
                Collider2D hit = overlap.Result[0];
                ApplyStun(hit, stunTime);

                float hold = 0f;
                while (hold < holdTime && hit != null)
                {
                    hold += Time.deltaTime;
                    yield return null;
                }
            }
        }

        private Vector2 FollowTarget(Vector2 cross, Transform target)
        {
            if (target == null) return cross;
            Vector2 next = Vector2.MoveTowards(cross, target.position, crossSpeed * Time.deltaTime);
            return ClampCross(next);
        }

        private Vector2 ClampCross(Vector2 pos)
        {
            return BossPos + Vector2.ClampMagnitude(pos - BossPos, maxDistance);
        }
    }
}
