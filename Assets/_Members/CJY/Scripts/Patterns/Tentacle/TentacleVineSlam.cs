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
            Transform target = Target;
            Vector2 size = new(length, thickness);

            for (int i = 0; i < angles.Length; i++)
            {
                if (target == null) yield break;

                Vector2 center = target.position;
                Boss.RenderCompo.PlayAnim(BossAnim.PATTERN1);
                yield return new WaitForSeconds(windup);

                HitBox(center, size, angles[i], Damage(damageMulti));
                yield return new WaitForSeconds(interval);
            }
        }
    }
}
