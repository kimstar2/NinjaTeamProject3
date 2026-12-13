using System.Collections;
using System.Collections.Generic;
using _Members.CJY.Scripts.Visual;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.PJH._01.Script.Skill;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.ServiceLocatorSystem.PoolService;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns
{
    public abstract class BossPattern : MonoBehaviour
    {
        [SerializeField] private float coolTime = 5f;

        [SerializeField] private bool useGlobalCool = true;
        [SerializeField] private float minRange = 0f;
        [SerializeField] private float maxRange = 99f;

        [Header("Visual")]
        [SerializeField] private Sprite boxSprite;
        [SerializeField] private Sprite circleSprite;

        public bool UseGlobalCool => useGlobalCool;

        protected Boss Boss { get; private set; }
        protected Transform Target => Boss.Target;
        protected Vector2 BossPos => Boss.transform.position;

        private readonly HashSet<Object> _hitOnce = new();
        private readonly List<PatternVisual> _visuals = new();
        private float _readyTime;
        private bool _hitSignal;

        public void Init(Boss boss)
        {
            Boss = boss;
        }

        public virtual bool CanPlay()
        {
            if (Time.time < _readyTime) return false;
            if (useGlobalCool && !Boss.IsAllCoolReady) return false;
            if (Target == null) return false;

            float dist = Vector2.Distance(BossPos, Target.position);
            return dist >= minRange && dist <= maxRange;
        }
        
        private void OnDrawGizmosSelected()
        {
            Vector3 center = transform.root.position;

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(center, minRange);
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(center, maxRange);
        }

        
        public void StartCool() => _readyTime = Time.time + coolTime;

        public abstract IEnumerator Play();

        public void Cancel()
        {
            ClearVisuals();
            OnCancel();
        }

        protected virtual void OnCancel() { }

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
        
        protected bool FirstHit(Collider2D target)
        {
            AbstractAgent agent = target.GetComponentInParent<AbstractAgent>();
            return _hitOnce.Add(agent != null ? agent : target);
        }

        private void ApplyHits(BaseOverlap overlap, int damage)
        {
            for (int i = 0; i < overlap.Count; i++)
            {
                Collider2D target = overlap.Result[i];
                if (FirstHit(target)) ApplyDamage(target, damage);
            }
        }

        protected void ApplyDamage(Component target, int damage)
        {
            AbstractAgent agent = target.GetComponentInParent<AbstractAgent>();
            if (agent == null || agent.IsDead || agent.HitBox == null) return;

            Vector2 dir = ((Vector2)agent.transform.position - BossPos).normalized;
            agent.HitBox.ApplyDamage(new DamageData(damage, dir, agent.HitBox));
        }

        protected static void ApplyStun(Component target, float duration)
        {
            AbstractAgent agent = target.GetComponentInParent<AbstractAgent>();
            if (agent == null || agent.IsDead) return;

            StatusEffects effects = agent.GetModule<StatusEffects>();
            if (effects != null) effects.ApplyStun(duration);
        }

        protected static void ApplyKnockback(Component target, Vector2 force)
        {
            AbstractAgent agent = target.GetComponentInParent<AbstractAgent>();
            if (agent == null || agent.IsDead) return;

            Rigidbody2D rb = agent.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity += force;
        }

        protected static void PlaySfx(SoundClipSO clip)
        {
            if (clip == null) return;

            ServiceLocator.GetService<IAudioService>()?.PlaySfx(clip);
        }

        protected PatternVisual ShowBox(Vector2 center, Vector2 size, float angle)
        {
            return ShowVisual(Boss.BoxVisual, center, size, angle, boxSprite);
        }

        protected PatternVisual ShowCircle(Vector2 center, float radius)
        {
            return ShowVisual(Boss.CircleVisual, center, Vector2.one * (radius * 2f), 0f, circleSprite);
        }

        protected void HitVisual(PatternVisual visual)
        {
            if (visual == null) return;

            _visuals.Remove(visual);
            visual.Hit();
        }

        private PatternVisual ShowVisual(PoolItemSO item, Vector2 center, Vector2 size, float angle, Sprite sprite)
        {
            if (item == null) return null;

            IPoolingService pool = ServiceLocator.GetService<IPoolingService>();
            if (pool?.Pop(item) is not PatternVisual visual) return null;

            visual.Show(center, size, angle, sprite);
            _visuals.Add(visual);
            return visual;
        }

        private void ClearVisuals()
        {
            foreach (PatternVisual visual in _visuals)
            {
                if (visual != null) visual.Release();
            }
            _visuals.Clear();
        }

        public void ReceiveHit() => _hitSignal = true;

        protected void ClearHitSignal() => _hitSignal = false;

        protected IEnumerator WaitHit(float timeout, bool clear = true)
        {
            if (clear) _hitSignal = false;
            float t = 0f;
            while (!_hitSignal && t < timeout)
            {
                t += Time.deltaTime;
                yield return null;
            }
        }
    }
}
