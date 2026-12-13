using System.Collections;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Stab
{
    public abstract class StabPattern : BossPattern
    {
        [Header("Phase")]
        [SerializeField, Range(0f, 1f)] private float openHpRatio = 1f;

        [Header("Wall")]
        [SerializeField] private LayerMask wallMask;

        public override bool CanPlay()
        {
            if (!base.CanPlay()) return false;

            BossHealth health = Boss.HealthCompo;
            return health.MaxHp <= 0 || (float)health.CurHp / health.MaxHp <= openHpRatio;
        }

        protected float WallDistance(Vector2 start, Vector2 dir, float maxDistance)
        {
            if (wallMask == 0) return maxDistance;

            RaycastHit2D hit = Physics2D.Raycast(start, dir, maxDistance, wallMask);
            return hit.collider != null ? hit.distance : maxDistance;
        }

        protected IEnumerator DashRoutine(Vector2 dir, float length, float speed, float width, int damage)
        {
            Vector2 start = BossPos;
            ResetHits();
            Boss.MoveCompo.Move(dir, speed);

            float maxTime = length / speed + 0.25f;
            float t = 0f;
            while (t < maxTime && Vector2.Distance(start, BossPos) < length)
            {
                t += Time.deltaTime;
                HitOnce(OverlapCircle(BossPos, width * 0.5f), damage);
                yield return null;
            }

            Boss.MoveCompo.StopMove();
        }

        protected void HitOnce(BaseOverlap overlap, int damage)
        {
            for (int i = 0; i < overlap.Count; i++)
            {
                Collider2D hit = overlap.Result[i];
                if (FirstHit(hit)) ApplyDamage(hit, damage);
            }
        }

        protected void Teleport(Vector2 pos)
        {
            Boss.MoveCompo.StopMove();

            Rigidbody2D rigid = Boss.GetComponent<Rigidbody2D>();
            if (rigid != null)
            {
                rigid.position = pos;
                rigid.linearVelocity = Vector2.zero;
            }
            Boss.transform.position = pos;
        }

        protected static float Angle(Vector2 dir) => Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    }
}
