using System.Collections;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    // 패턴1 
    public class TentacleVineSlam : BossPattern
    {
        [SerializeField] private float[] angles = { 90f, 60f, 120f };
        [SerializeField] private float length = 10f;
        [SerializeField] private float thickness = 1.6f;
        [SerializeField] private float windup = 0.7f;
        [SerializeField] private float interval = 0.35f;
        [SerializeField] private float damageMulti = 1.5f;

        public override IEnumerator Play()
        {
            Vector2 size = new(length, thickness);

            for (int i = 0; i < angles.Length; i++)
            {
                if (Target == null) yield break;

                Boss.PlayAnim(i % 2 == 0 ? "Pattern1_R" : "Pattern1_L");

                Vector2 center = Target.position;
                float angle = angles[i];

                SpriteRenderer warn = Track(BossTelegraph.Box(center, size, angle, warnColor));
                yield return new WaitForSeconds(windup);
                Untrack(warn);

                HitBox(center, size, angle, Damage(damageMulti));
                yield return Flash(BossTelegraph.Box(center, size, angle, hitColor));
                yield return new WaitForSeconds(interval);
            }
        }
    }
}
