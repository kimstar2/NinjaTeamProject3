using System.Collections;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Tentacle
{
    // 평타
    public class TentacleAttack : BossPattern
    {
        [SerializeField] private Vector2 boxSize = new Vector2(3f, 1.5f);
        [SerializeField] private float windup = 0.5f;
        [SerializeField] private float recover = 0.4f;

        [Header("Sound")]
        [SerializeField] private SoundClipSO hitSound;

        private Vector2 _center;
        private PatternVisual _visual;

        public override IEnumerator Play()
        {
            Transform target = Target;
            if (target == null) yield break;

            float facing = target.position.x < BossPos.x ? -1f : 1f;
            _center = BossPos + Vector2.right * (facing * boxSize.x * 0.5f);

            Boss.RenderCompo.Flip(target.position);
            Boss.RenderCompo.PlayAnim(BossAnim.ATTACK);
            _visual = ShowBox(_center, boxSize, 0f);
            yield return WaitHit(windup);

            AttackTime();
            yield return new WaitForSeconds(recover);
        }

        public void AttackTime()
        {
            HitBox(_center, boxSize, 0f, Damage());
            PlaySfx(hitSound);
            HitVisual(_visual);
            _visual = null;
        }
    }
}
