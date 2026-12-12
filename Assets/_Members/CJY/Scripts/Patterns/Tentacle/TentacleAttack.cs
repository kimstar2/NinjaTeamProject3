using System.Collections;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    // 평타
    public class TentacleAttack : BossPattern
    {
        [SerializeField] private Vector2 boxSize = new Vector2(3f, 1.5f);
        [SerializeField] private float windup = 0.5f;
        [SerializeField] private float recover = 0.4f;

        private Transform _target;

        public override IEnumerator Play()
        {
            _target = Target;
            if (_target == null) yield break;

            Boss.RenderCompo.Flip(_target.position);
            Boss.RenderCompo.PlayAnim(BossAnim.ATTACK);
            yield return new WaitForSeconds(windup);

            AttackTime();
            yield return new WaitForSeconds(recover);
        }

        public void AttackTime()
        {
            if (_target == null) return;

            float facing = _target.position.x < BossPos.x ? -1f : 1f;
            Vector2 center = BossPos + Vector2.right * (facing * boxSize.x * 0.5f);
            HitBox(center, boxSize, 0f, Damage());
        }
    }
}
