using System.Collections;
using _Members.CJY.Scripts.Feedback;
using _Members.CJY.Scripts.Patterns;
using _Members.KJY._01.Scripts.Object.Detector;
using _TevLib.ServiceLocatorSystem.PoolService;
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

        [Header("Hit")]
        [SerializeField] private BoxOverlap boxHit;
        [SerializeField] private CircleOverlap circleHit;
        public BoxOverlap BoxHit => boxHit;
        public CircleOverlap CircleHit => circleHit;

        [Header("Pattern Visual")]
        [SerializeField] private PoolItemSO boxVisual;
        [SerializeField] private PoolItemSO circleVisual;
        public PoolItemSO BoxVisual => boxVisual;
        public PoolItemSO CircleVisual => circleVisual;

        [SerializeField] private BossPattern attack;
        [SerializeField] private BossPattern[] patterns = new BossPattern[4];

        public Transform Target { get; private set; }
        public bool IsDead => HealthCompo != null && HealthCompo.IsDead;
        public bool IsPatternPlaying => _playing != null;

        private BossPattern _playing;
        private Coroutine _patternRoutine;
        private bool _holdBattle;
        private float _globalPatternReadyTime;
        public bool IsAllCoolReady => Time.time >= _globalPatternReadyTime;
        # endregion
        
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
            _bt.SetVariableValue("Boss", this);
            _bt.SetVariableValue("Attack", attack);
            for (int i = 0; i < patterns.Length; i++)
            {
                _bt.SetVariableValue($"Pattern{i + 1}", patterns[i]);
            }
        }

        private void Start()
        {
            HealthCompo.OnDead += HandleDead;
            HealthCompo.OnHit += HandleHit;
            RenderCompo.OnBossHit += HandleBossHit;

            if (!_holdBattle) StartBattle();
        }

        private void OnDestroy()
        {
            if (HealthCompo == null) return;
            HealthCompo.OnDead -= HandleDead;
            HealthCompo.OnHit -= HandleHit;
            RenderCompo.OnBossHit -= HandleBossHit;
        }

        private void Update()
        {
            if (IsDead || _holdBattle) return;

            Target = DetectTarget();
            _bt.SetVariableValue("Target", Target);
            RenderCompo.SetMove(MoveCompo.CurrentSpeed);
            
            if (Target != null && !IsPatternPlaying)
                RenderCompo.Flip(Target.position);
        }

        private Transform DetectTarget()
        {
            Collider2D col = Physics2D.OverlapCircle(transform.position, bossData.DetectRange, bossData.AttackTarget);
            return col != null ? col.transform : null;
        } 
        
        public void HoldBattle()
        {
            _holdBattle = true;
            GetComponent<BehaviorGraphAgent>().enabled = false;
        }

        public void StartBattle()
        {
            _holdBattle = false;
            _bt.enabled = true;
            _globalPatternReadyTime = Time.time + bossData.PatternCool;
        }

        private void StartGlobalCool(BossPattern pattern)
        {
            if (pattern.UseGlobalCool)
            {
                _globalPatternReadyTime = Time.time + bossData.PatternCool;
            }
        }
        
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

            StartGlobalCool(_playing);
            _playing.Cancel();
            _playing = null;
            MoveCompo.StopMove();
            RenderCompo.StopAnim();
        }

        private IEnumerator PatternWrapper(BossPattern pattern)
        {
            yield return pattern.Play();
            StartGlobalCool(pattern);
            _patternRoutine = null;
            _playing = null;
        }

        private void HandleHit(int damage)
        {
            if (HitFeedback != null) HitFeedback.PlayFeedback();
        }
        private void HandleBossHit()
        {
            if (_playing == null) return;

            _playing.ReceiveHit();
        }
        
        private void HandleDead()
        {
            StopPattern();
            MoveCompo.StopMove();
            Target = null;
            _bt.enabled = false;
            
            RenderCompo.PlayAnim(BossAnim.DEAD);
            foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
                col.enabled = false;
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
