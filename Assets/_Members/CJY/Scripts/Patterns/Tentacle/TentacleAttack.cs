using System.Collections;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    // 평타
    public class TentacleAttack : BossPattern
    {
        [SerializeField] private Vector2 boxSize = new(3f, 1.5f);
        [SerializeField] private float windup = 0.5f;
        [SerializeField] private float recover = 0.4f;

        public override IEnumerator Play()
        {
            if (Target == null) yield break;

            Boss.RenderCompo.Flip(Target.position);
            float facing = Target.position.x < BossPos.x ? -1f : 1f;
            Vector2 center = BossPos + Vector2.right * (facing * boxSize.x * 0.5f);

            Boss.PlayAnim("Attack");
            SpriteRenderer warn = Track(BossTelegraph.Box(center, boxSize, 0f, warnColor));
            yield return new WaitForSeconds(windup);
            Untrack(warn);

            HitBox(center, boxSize, 0f, Damage());
            yield return Flash(BossTelegraph.Box(center, boxSize, 0f, hitColor));
            yield return new WaitForSeconds(recover);
        }
    }
}
