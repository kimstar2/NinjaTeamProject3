using System.Collections;
using System.Collections.Generic;
using _Members.CJY.Scripts.Feedback;
using _Members.CJY.Scripts.Patterns;
using _Members.KJY._01.Scripts.Object.Detector;
using Unity.Behavior;
using UnityEngine;

namespace _Members.CJY.Scripts
{
    public class Boss : MonoBehaviour
    {
        #region 세팅
        public BossMover MoveCompo { get; private set; }
        public BossRenderer RenderCompo { get; private set; }
        public BossHealth HealthCompo { get; private set; }
        public FeedbackPlayer HitFeedback { get; private set; }

        private BehaviorGraphAgent _bt;

        [SerializeField] private BossDataSO bossData;
        public BossDataSO BossData => bossData;

        [Header("Visual")]
        [SerializeField] private Animator animator;
        
        [Header("Hit")]
        [SerializeField] private BoxOverlap boxHit;
        [SerializeField] private CircleOverlap circleHit;
        public BoxOverlap BoxHit => boxHit;
        public CircleOverlap CircleHit => circleHit;
        
        [SerializeField] private BossPattern attack;
        [SerializeField] private BossPattern[] patterns = new BossPattern[4];

        public Transform Target { get; private set; }
        public bool IsDead => HealthCompo != null && HealthCompo.IsDead;
        public bool IsPatternPlaying => _playing != null;
        
        private HashSet<string> _animTriggers;

        private BossPattern _playing;
        private Coroutine _patternRoutine;
        private bool _holdBattle;
        # endregion

        #region 
        private void Awake()
        {
            MoveCompo = GetComponent<BossMover>();
            RenderCompo = GetComponentInChildren<BossRenderer>();
            HealthCompo = GetComponent<BossHealth>();
            HitFeedback = GetComponentInChildren<FeedbackPlayer>();
            _bt = GetComponent<BehaviorGraphAgent>();

            HealthCompo.Init(bossData.HP);

            if (attack != null) attack.Init(this);
            foreach (BossPattern pattern in patterns)
            {
                if (pattern != null) pattern.Init(this);
            }
            
            _bt.SetVariableValue("DetectRange", bossData.DetectRange);
            _bt.SetVariableValue("AttackRange", bossData.AttackRange);
        }

        private void Start()
        {
            HealthCompo.OnDead += HandleDead;
            HealthCompo.OnHit += HandleHit;

            if (!_holdBattle) StartBattle();
        }

        private void OnDestroy()
        {
            if (HealthCompo == null) return;
            HealthCompo.OnDead -= HandleDead;
            HealthCompo.OnHit -= HandleHit;
        }

        private void Update()
        {
            if (IsDead || _holdBattle) return;

            Target = DetectTarget();
            _bt.SetVariableValue("Target", Target);
            if (Target != null && !IsPatternPlaying)
                RenderCompo.Flip(Target.position);
        }

        private Transform DetectTarget()
        {
            Collider2D col = Physics2D.OverlapCircle(transform.position, bossData.DetectRange, bossData.AttackTarget);
            return col != null ? col.transform : null;
        }
        #endregion

        #region 전투 시작
        public void HoldBattle()
        {
            _holdBattle = true;
            GetComponent<BehaviorGraphAgent>().enabled = false;
        }

        public void StartBattle()
        {
            _holdBattle = false;
            _bt.enabled = true;
        }
        #endregion

        #region 패턴 

        public void PlayPattern(BossPattern pattern)
        {
            StopPattern();
            MoveCompo.StopMove();
            pattern.StartCool();

            _playing = pattern;
            _patternRoutine = StartCoroutine(PatternWrapper(pattern));
        }

        public void StopPattern()
        {
            if (_playing == null) return;

            if (_patternRoutine != null) StopCoroutine(_patternRoutine);
            _patternRoutine = null;

            _playing.Cancel();
            _playing = null;
            MoveCompo.StopMove();
        }

        private IEnumerator PatternWrapper(BossPattern pattern)
        {
            yield return pattern.Play();
            _patternRoutine = null;
            _playing = null;
        }
        #endregion

        #region 피격
        private void HandleHit(int damage)
        {
            if (HitFeedback != null) HitFeedback.PlayFeedback();
        }

        private void HandleDead()
        {
            StopPattern();
            MoveCompo.StopMove();
            Target = null;
            _bt.enabled = false;

            PlayAnim("Dead");
            foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
                col.enabled = false;
        }
        #endregion

        public void PlayAnim(string trigger)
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

        private void OnDrawGizmos()
        {
            if (bossData == null) return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, bossData.AttackRange);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, bossData.DetectRange);
        }
    }
}
