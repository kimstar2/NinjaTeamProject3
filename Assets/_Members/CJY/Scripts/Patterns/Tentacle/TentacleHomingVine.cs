using System.Collections;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    public class TentacleHomingVine : BossPattern
    {
        [SerializeField] private Color bindColor = new(0.2f, 0.5f, 1f, 0.7f);
        [SerializeField] private Vector2 sideOffset = new(2.5f, 0.5f);
        [SerializeField] private float windup = 0.8f;
        [SerializeField] private float vineWidth = 1.2f;
        [SerializeField] private float growSpeed = 14f;
        [SerializeField] private float crossSpeed = 5f;
        [SerializeField] private float maxDistance = 12f;
        [SerializeField] private float bindSize = 1.6f;
        [SerializeField] private float stunTime = 3f;
        [SerializeField] private float holdTime = 0.6f;

        private const float DiamondAngle = 45f;

        public override IEnumerator Play()
        {
            if (Target == null) yield break;

            Boss.PlayAnim("Pattern2");

            Vector2 cross = ClampCross(Target.position);

            LineRenderer warnL = Track(BossTelegraph.Line(warnColor, vineWidth));
            LineRenderer warnR = Track(BossTelegraph.Line(warnColor, vineWidth));
            SpriteRenderer zone = Track(BossTelegraph.Box(cross, Vector2.one * bindSize, DiamondAngle, bindColor));

            float t = 0f;
            while (t < windup)
            {
                t += Time.deltaTime;
                cross = FollowTarget(cross);

                SetLine(warnL, LeftOrigin, cross);
                SetLine(warnR, RightOrigin, cross);
                zone.transform.position = cross;
                yield return null;
            }

            Untrack(warnL);
            Untrack(warnR);

            LineRenderer vineL = Track(BossTelegraph.Line(hitColor, vineWidth));
            LineRenderer vineR = Track(BossTelegraph.Line(hitColor, vineWidth));

            float grown = 0f;
            while (true)
            {
                grown += growSpeed * Time.deltaTime;
                cross = FollowTarget(cross);
                zone.transform.position = cross;

                bool reachL = GrowVine(vineL, LeftOrigin, cross, grown);
                bool reachR = GrowVine(vineR, RightOrigin, cross, grown);
                if (reachL && reachR) break;

                yield return null;
            }

            BaseOverlap overlap = OverlapBox(cross, Vector2.one * bindSize, DiamondAngle);
            if (overlap.Count > 0)
            {
                Collider2D hit = overlap.Result[0];
                ApplyStun(hit, stunTime);

                float hold = 0f;
                while (hold < holdTime && hit != null)
                {
                    hold += Time.deltaTime;
                    Vector2 pos = hit.transform.position;
                    SetLine(vineL, LeftOrigin, pos);
                    SetLine(vineR, RightOrigin, pos);
                    zone.transform.position = pos;
                    yield return null;
                }
            }

            Untrack(vineL);
            Untrack(vineR);
            Untrack(zone);
        }

        private Vector2 LeftOrigin => BossPos + new Vector2(-sideOffset.x, sideOffset.y);
        private Vector2 RightOrigin => BossPos + sideOffset;

        private Vector2 FollowTarget(Vector2 cross)
        {
            if (Target == null) return cross;
            Vector2 next = Vector2.MoveTowards(cross, Target.position, crossSpeed * Time.deltaTime);
            return ClampCross(next);
        }

        private Vector2 ClampCross(Vector2 pos)
        {
            return BossPos + Vector2.ClampMagnitude(pos - BossPos, maxDistance);
        }
        
        private static bool GrowVine(LineRenderer vine, Vector2 origin, Vector2 cross, float grown)
        {
            Vector2 toCross = cross - origin;
            float length = toCross.magnitude;
            Vector2 tip = length > grown ? origin + toCross / length * grown : cross;

            SetLine(vine, origin, tip);
            return grown >= length;
        }

        private static void SetLine(LineRenderer line, Vector2 from, Vector2 to)
        {
            line.SetPosition(0, from);
            line.SetPosition(1, to);
        }
    }
}
