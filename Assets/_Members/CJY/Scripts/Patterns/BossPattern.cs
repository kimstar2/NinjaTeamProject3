using System.Collections;
using System.Collections.Generic;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns
{
    public abstract class BossPattern : MonoBehaviour
    {
        [SerializeField] private float coolTime = 5f;
        [SerializeField] protected Color warnColor = new(1f, 0.1f, 0.1f, 0.25f);
        [SerializeField] protected Color hitColor = new(0.6f, 0.2f, 1f, 0.6f);
        [SerializeField] private float hitFlashTime = 0.12f;

        protected Boss Boss { get; private set; }
        protected Transform Target => Boss.Target;
        protected Vector2 BossPos => Boss.transform.position;

        private readonly List<GameObject> _spawned = new();
        private readonly HashSet<Object> _hitOnce = new();
        private WaitForSeconds _flashWait;
        private float _readyTime;

        public void Init(Boss boss)
        {
            Boss = boss;
            _flashWait = new WaitForSeconds(hitFlashTime);
        }

        public virtual bool CanPlay() => Time.time >= _readyTime;
        public void StartCool() => _readyTime = Time.time + coolTime;

        public abstract IEnumerator Play();

        public void Cancel()
        {
            ClearSpawned();
            OnCancel();
        }

        protected virtual void OnCancel() { }

        protected virtual void OnDestroy() => ClearSpawned();

        #region 판정
        protected int Damage(float multi = 1f) => Mathf.RoundToInt(Boss.BossData.AttackPower * multi);

        protected BaseOverlap OverlapBox(Vector2 center, Vector2 size, float angle)
        {
            BoxOverlap box = Boss.BoxHit;
            box.SetWorldBox(center, size, angle);
            box.Detect();
            return box;
        }

        protected BaseOverlap OverlapCircle(Vector2 center, float radius)
        {
            CircleOverlap circle = Boss.CircleHit;
            circle.TargetTransform.position = center;
            circle.SetRadius(radius);
            circle.Detect();
            return circle;
        }

        protected void HitBox(Vector2 center, Vector2 size, float angle, int damage)
        {
            ResetHits();
            ApplyHits(OverlapBox(center, size, angle), damage);
        }

        protected void HitCircle(Vector2 center, float radius, int damage)
        {
            ResetHits();
            ApplyHits(OverlapCircle(center, radius), damage);
        }

        protected void ResetHits() => _hitOnce.Clear();
        
        protected bool FirstHit(Collider2D target) => _hitOnce.Add(target.transform.root);

        private void ApplyHits(BaseOverlap overlap, int damage)
        {
            for (int i = 0; i < overlap.Count; i++)
            {
                Collider2D target = overlap.Result[i];
                if (FirstHit(target)) ApplyDamage(target, damage);
            }
        }

        protected static void ApplyDamage(Component target, int damage)
        {
            target.GetComponentInParent<IDamageable>()?.TakeDamage(damage);
        }

        protected static void ApplyStun(Component target, float duration)
        {
            target.GetComponentInParent<IStunnable>()?.Stun(duration);
        }

        protected static void ApplyKnockback(Component target, Vector2 force)
        {
            target.GetComponentInParent<IKnockbackable>()?.Knockback(force);
        }
        #endregion

        #region 표시
        protected T Track<T>(T comp) where T : Component
        {
            if (comp != null) _spawned.Add(comp.gameObject);
            return comp;
        }

        protected void Untrack(Component comp)
        {
            if (comp == null) return;
            _spawned.Remove(comp.gameObject);
            Destroy(comp.gameObject);
        }

        protected IEnumerator Flash(SpriteRenderer sr)
        {
            Track(sr);
            yield return _flashWait;
            Untrack(sr);
        }

        private void ClearSpawned()
        {
            foreach (GameObject go in _spawned)
            {
                if (go != null) Destroy(go);
            }
            _spawned.Clear();
        }
        #endregion
    }
}
