using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _Members.CJY.Scripts
{
    public class TentacleBoss : AbstractBoss
    {
        #region 설정값
        [Header("Visual")]
        [SerializeField] private Animator animator;
        [SerializeField] private Color warnColor = new(1f, 0.1f, 0.1f, 0.25f);
        [SerializeField] private Color hitColor = new(0.6f, 0.2f, 1f, 0.6f);
        [SerializeField] private Color bindColor = new(0.2f, 0.5f, 1f, 0.7f);
        [SerializeField] private float hitFlashTime = 0.12f;

        [Header("패턴 선택")]
        [SerializeField] private float firstPatternDelay = 3f;
        [SerializeField] private float patternGap = 4f;
        [SerializeField] private float p1Cool = 8f;
        [SerializeField] private float p2Cool = 12f;
        [SerializeField] private float p3Cool = 15f;
        [SerializeField] private float p4Cool = 20f;

        [Header("평타")]
        [SerializeField] private Vector2 attackBoxSize = new(3f, 1.5f);
        [SerializeField] private float attackWindup = 0.5f;
        [SerializeField] private float attackRecover = 0.4f;

        [Header("패턴1 - 덩굴 일자 내려치기 3연타")]
        [SerializeField] private float[] p1Angles = { 90f, 60f, 120f };
        [SerializeField] private float p1Length = 10f;
        [SerializeField] private float p1Thickness = 1.6f;
        [SerializeField] private float p1Windup = 0.7f;
        [SerializeField] private float p1Interval = 0.35f;
        [SerializeField] private float p1DamageMulti = 1.5f;

        [Header("패턴2 - 유도 덩굴 속박")]
        [SerializeField] private float p2Windup = 0.8f;
        [SerializeField] private float p2Speed = 8f;
        [SerializeField] private float p2TurnSpeed = 120f; // 초당 회전각
        [SerializeField] private float p2MaxDistance = 12f;
        [SerializeField] private float p2HitRadius = 0.8f;
        [SerializeField] private float p2StunTime = 3f;
        [SerializeField] private float p2HoldTime = 0.6f;

        [Header("패턴3 - 움직이면 속박")]
        [SerializeField] private int p3Count = 3;
        [SerializeField] private float p3Windup = 0.5f;
        [SerializeField] private float p3Width = 14f;
        [SerializeField] private float p3Distance = 9f;
        [SerializeField] private float p3SweepTime = 0.5f;
        [SerializeField] private float p3Interval = 0.4f;
        [SerializeField] private float p3MoveThreshold = 0.5f;
        [SerializeField] private float p3StunTime = 2f;

        [Header("패턴4 - 돌진 3연계")]
        [SerializeField] private float p4DashWindup = 0.6f;
        [SerializeField] private float p4DashSpeed = 18f;
        [SerializeField] private float p4DashMaxDistance = 10f;
        [SerializeField] private float p4DashWidth = 1.5f;
        [SerializeField] private float p4SpinRadius = 3f;
        [SerializeField] private float p4SpinWindup = 0.35f;
        [SerializeField] private float p4KnockbackPower = 14f;
        [SerializeField] private float p4StepDelay = 0.3f;
        #endregion

        private static readonly BossActionType[] SpecialPatterns =
        {
            BossActionType.SPATTACK1,
            BossActionType.SPATTACK2,
            BossActionType.SPATTACK3,
            BossActionType.SPATTACK4,
        };

        private readonly List<BossActionType> _candidates = new();
        private readonly List<GameObject> _spawned = new();
        private readonly HashSet<Object> _hitOnce = new();
        private readonly List<Collider2D> _dashHits = new();
        private HashSet<string> _animTriggers;

        private float _nextSpecialTime;
        private Transform _lastTarget;
        private Vector2 _lastTargetPos;
        private float _targetSpeed;
        
        public override void StartBattle()
        {
            base.StartBattle();
            _nextSpecialTime = Time.time + firstPatternDelay;
        }

        protected override void Update()
        {
            base.Update();
            TrackTargetSpeed();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            ClearSpawned();
        }
        
        private void TrackTargetSpeed()
        {
            if (Target == null || Time.deltaTime <= 0f)
            {
                _targetSpeed = 0f;
                _lastTarget = null;
                return;
            }

            Vector2 pos = Target.position;
            _targetSpeed = Target == _lastTarget ? (pos - _lastTargetPos).magnitude / Time.deltaTime : 0f;
            _lastTarget = Target;
            _lastTargetPos = pos;
        }

        #region 패턴 선택 / 쿨타임
        public override BossActionType SelectPattern()
        {
            if (Target == null) return BossActionType.CHASE;

            if (Time.time >= _nextSpecialTime)
            {
                _candidates.Clear();
                foreach (BossActionType p in SpecialPatterns)
                {
                    if (IsCoolReady(p)) _candidates.Add(p);
                }

                if (_candidates.Count > 0)
                {
                    _nextSpecialTime = Time.time + patternGap;
                    return _candidates[Random.Range(0, _candidates.Count)];
                }
            }

            float dist = Vector2.Distance(transform.position, Target.position);
            if (dist <= BossData.AttackRange && IsCoolReady(BossActionType.ATTACK))
                return BossActionType.ATTACK;

            return BossActionType.CHASE;
        }

        protected override float GetCoolTime(BossActionType pattern)
        {
            switch (pattern)
            {
                case BossActionType.SPATTACK1: return p1Cool;
                case BossActionType.SPATTACK2: return p2Cool;
                case BossActionType.SPATTACK3: return p3Cool;
                case BossActionType.SPATTACK4: return p4Cool;
                default: return base.GetCoolTime(pattern);
            }
        }
        #endregion

        #region 평타
        protected override IEnumerator AttackRoutine()
        {
            if (Target == null) yield break;

            RenderCompo.Flip(Target.position);
            float facing = Target.position.x < transform.position.x ? -1f : 1f;
            Vector2 center = (Vector2)transform.position + Vector2.right * (facing * attackBoxSize.x * 0.5f);

            PlayAnim("Attack");
            SpriteRenderer warn = Track(BossTelegraph.Box(center, attackBoxSize, 0f, warnColor));
            yield return new WaitForSeconds(attackWindup);
            Untrack(warn);

            HitBox(center, attackBoxSize, 0f, Damage());
            yield return Flash(BossTelegraph.Box(center, attackBoxSize, 0f, hitColor));
            yield return new WaitForSeconds(attackRecover);
        }
        #endregion

        #region 패턴1
        protected override IEnumerator SpAttack1Routine()
        {
            Vector2 size = new(p1Length, p1Thickness);

            for (int i = 0; i < p1Angles.Length; i++)
            {
                if (Target == null) yield break;

                PlayAnim(i % 2 == 0 ? "Pattern1_R" : "Pattern1_L");

                Vector2 center = Target.position;
                float angle = p1Angles[i];

                SpriteRenderer warn = Track(BossTelegraph.Box(center, size, angle, warnColor));
                yield return new WaitForSeconds(p1Windup);
                Untrack(warn);

                HitBox(center, size, angle, Damage(p1DamageMulti));
                yield return Flash(BossTelegraph.Box(center, size, angle, hitColor));
                yield return new WaitForSeconds(p1Interval);
            }
        }
        #endregion

        #region 패턴2 
        protected override IEnumerator SpAttack2Routine()
        {
            if (Target == null) yield break;

            PlayAnim("Pattern2");
            yield return new WaitForSeconds(p2Windup);
            if (Target == null) yield break;

            Vector2 tip = transform.position;
            Vector2 dir = ((Vector2)Target.position - tip).normalized;
            float traveled = 0f;

            LineRenderer vine = Track(BossTelegraph.Line(hitColor, 0.35f));
            SpriteRenderer tipMark = Track(BossTelegraph.Circle(tip, p2HitRadius, bindColor));

            while (traveled < p2MaxDistance)
            {
                if (Target != null)
                {
                    Vector2 want = ((Vector2)Target.position - tip).normalized;
                    dir = Vector3.RotateTowards(dir, want, p2TurnSpeed * Mathf.Deg2Rad * Time.deltaTime, 0f);
                }

                float step = p2Speed * Time.deltaTime;
                tip += dir * step;
                traveled += step;

                vine.SetPosition(0, transform.position);
                vine.SetPosition(1, tip);
                tipMark.transform.position = tip;

                Collider2D hit = Physics2D.OverlapCircle(tip, p2HitRadius, BossData.AttackTarget);
                if (hit != null)
                {
                    ApplyStun(hit, p2StunTime);

                    float t = 0f;
                    while (t < p2HoldTime && hit != null)
                    {
                        t += Time.deltaTime;
                        vine.SetPosition(0, transform.position);
                        vine.SetPosition(1, hit.transform.position);
                        tipMark.transform.position = hit.transform.position;
                        yield return null;
                    }
                    break;
                }

                yield return null;
            }

            Untrack(vine);
            Untrack(tipMark);
        }
        #endregion

        #region 패턴3 
        protected override IEnumerator SpAttack3Routine()
        {
            PlayAnim("Pattern3");

            for (int i = 0; i < p3Count; i++)
            {
                Vector2 start = transform.position;
                Vector2 dir = Target != null ? ((Vector2)Target.position - start).normalized : Vector2.down;
                if (dir == Vector2.zero) dir = Vector2.down;
                Vector2 perp = new(-dir.y, dir.x);
                float dirAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

                Vector2 areaCenter = start + dir * (p3Distance * 0.5f);
                SpriteRenderer area = Track(BossTelegraph.Box(areaCenter, new Vector2(p3Distance, p3Width), dirAngle, warnColor));
                yield return new WaitForSeconds(p3Windup);
                
                SpriteRenderer bar = Track(BossTelegraph.Box(start, new Vector2(p3Width, 0.25f), dirAngle + 90f, bindColor));

                bool judged = false;
                float prevAlong = 0f;
                float t = 0f;

                while (t < p3SweepTime)
                {
                    t += Time.deltaTime;
                    float along = Mathf.Lerp(0f, p3Distance, t / p3SweepTime);
                    bar.transform.position = start + dir * along;
                    
                    if (!judged && Target != null)
                    {
                        Vector2 rel = (Vector2)Target.position - start;
                        float targetAlong = Vector2.Dot(rel, dir);
                        float targetAcross = Vector2.Dot(rel, perp);

                        if (Mathf.Abs(targetAcross) <= p3Width * 0.5f &&
                            targetAlong > prevAlong && targetAlong <= along)
                        {
                            judged = true;
                            if (_targetSpeed > p3MoveThreshold)
                                ApplyStun(Target, p3StunTime);
                        }
                    }

                    prevAlong = along;
                    yield return null;
                }

                Untrack(bar);
                Untrack(area);
                yield return new WaitForSeconds(p3Interval);
            }
        }
        #endregion

        #region 패턴4 
        protected override IEnumerator SpAttack4Routine()
        {
            // 돌진
            yield return DashRoutine("Pattern4_Dash", knockback: false);
            yield return new WaitForSeconds(p4StepDelay);

            // 회전 베기
            PlayAnim("Pattern4_Spin");
            Vector2 center = transform.position;
            SpriteRenderer warn = Track(BossTelegraph.Circle(center, p4SpinRadius, warnColor));
            yield return new WaitForSeconds(p4SpinWindup);
            Untrack(warn);

            center = transform.position;
            HitCircle(center, p4SpinRadius, Damage());
            yield return Flash(BossTelegraph.Circle(center, p4SpinRadius, hitColor));
            yield return new WaitForSeconds(p4StepDelay);

            // 밀쳐내기 돌진
            yield return DashRoutine("Pattern4_Push", knockback: true);
        }

        private IEnumerator DashRoutine(string anim, bool knockback)
        {
            if (Target == null) yield break;

            Vector2 start = transform.position;
            Vector2 toTarget = (Vector2)Target.position - start;
            float dist = Mathf.Min(toTarget.magnitude + 1f, p4DashMaxDistance);
            Vector2 dir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : Vector2.right;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            RenderCompo.Flip(Target.position);
            PlayAnim(anim);

            SpriteRenderer warn = Track(BossTelegraph.Box(start + dir * (dist * 0.5f),
                new Vector2(dist, p4DashWidth), angle, warnColor));
            yield return new WaitForSeconds(p4DashWindup);
            Untrack(warn);

            _hitOnce.Clear();
            MoveCompo.Move(dir, p4DashSpeed);

            ContactFilter2D filter = new() { useTriggers = Physics2D.queriesHitTriggers };
            filter.SetLayerMask(BossData.AttackTarget);

            float maxTime = dist / p4DashSpeed + 0.25f;
            float t = 0f;
            while (t < maxTime && Vector2.Distance(start, transform.position) < dist)
            {
                t += Time.deltaTime;

                Physics2D.OverlapCircle(transform.position, p4DashWidth * 0.5f, filter, _dashHits);
                foreach (Collider2D h in _dashHits)
                {
                    if (!_hitOnce.Add(h.transform.root)) continue;

                    ApplyDamage(h, Damage());
                    if (knockback)
                        h.GetComponentInParent<IKnockbackable>()?.Knockback(dir * p4KnockbackPower);
                }

                yield return null;
            }

            MoveCompo.StopMove();
        }
        #endregion

        #region 사망 / 취소
        protected override IEnumerator DeadRoutine()
        {
            ClearSpawned();
            PlayAnim("Dead");

            foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
                col.enabled = false;

            Debug.Log($"보스 처치");
            yield break;
        }

        protected override void OnPatternCanceled(BossActionType pattern)
        {
            ClearSpawned();
            MoveCompo.StopMove();
        }
        #endregion

        #region 판정 헬퍼
        private int Damage(float multi = 1f) => Mathf.RoundToInt(BossData.AttackPower * multi);

        private void HitBox(Vector2 center, Vector2 size, float angle, int damage)
        {
            _hitOnce.Clear();
            foreach (Collider2D h in Physics2D.OverlapBoxAll(center, size, angle, BossData.AttackTarget))
            {
                if (_hitOnce.Add(h.transform.root)) ApplyDamage(h, damage);
            }
        }

        private void HitCircle(Vector2 center, float radius, int damage)
        {
            _hitOnce.Clear();
            foreach (Collider2D h in Physics2D.OverlapCircleAll(center, radius, BossData.AttackTarget))
            {
                if (_hitOnce.Add(h.transform.root)) ApplyDamage(h, damage);
            }
        }

        private static void ApplyDamage(Component target, int damage)
        {
            target.GetComponentInParent<IDamageable>()?.TakeDamage(damage);
        }

        private static void ApplyStun(Component target, float duration)
        {
            target.GetComponentInParent<IStunnable>()?.Stun(duration);
        }
        #endregion

        #region 표시/애니메이션 
        private void PlayAnim(string trigger)
        {
            if (animator == null) return;

            if (_animTriggers == null)
            {
                _animTriggers = new HashSet<string>();
                foreach (AnimatorControllerParameter p in animator.parameters)
                {
                    if (p.type == AnimatorControllerParameterType.Trigger) _animTriggers.Add(p.name);
                }
            }

            if (_animTriggers.Contains(trigger)) animator.SetTrigger(trigger);
        }

        private T Track<T>(T comp) where T : Component
        {
            if (comp != null) _spawned.Add(comp.gameObject);
            return comp;
        }

        private void Untrack(Component comp)
        {
            if (comp == null) return;
            _spawned.Remove(comp.gameObject);
            Destroy(comp.gameObject);
        }

        private IEnumerator Flash(SpriteRenderer sr)
        {
            Track(sr);
            yield return new WaitForSeconds(hitFlashTime);
            Untrack(sr);
        }

        private void ClearSpawned()
        {
            foreach (GameObject go in _spawned)
                if (go != null) Destroy(go);
            _spawned.Clear();
        }
        #endregion
    }
}
