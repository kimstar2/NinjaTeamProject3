using System.Collections;
using System.Collections.Generic;
using _Members.CJY.Scripts;
using _Members.CJY.Scripts.Feedback;
using Unity.Behavior;
using UnityEngine;

public class AbstractBoss : MonoBehaviour
{
    #region 컴포넌트 세팅
    public BossMover MoveCompo { get; private set; }
    public BossRenderer RenderCompo { get; private set; }
    public BossHealth HealthCompo { get; private set; }
    public FeedbackPlayer HitFeedback { get; private set; }

    private BehaviorGraphAgent BT;

    #endregion

    #region SO데이터 받기
        [SerializeField] private BossDataSO bossData;
        public BossDataSO BossData => bossData;

        private int _hp => bossData.HP;

        private float _detectRange => bossData.DetectRange;
        private float _attackRange => bossData.AttackRange;
        private LayerMask _targetLayer => bossData.AttackTarget;

        private float _attackCool => bossData.AttackCool;
        private float _spAttackCool => bossData.SPAttackCool;
        private float _chargeCool => bossData.ChargeCool;
    #endregion

    #region 패턴 설정
    [Header("Boss Patterns")]
    [SerializeField] private List<BossActionType> patterns = new()
    {
        BossActionType.CHARGE,
        BossActionType.SPATTACK1,
        BossActionType.ATTACK,
    };
    
    [SerializeField] private float defaultPatternTime = 1f;
    #endregion

    #region BT 상태
    public Transform Target => _target != null ? _target.transform : null;
    
    public BossActionType CurAction => _actBt != null ? _actBt.Value : BossActionType.IDLE;

    public bool IsDead => HealthCompo != null && HealthCompo.IsDead;
    
    public bool IsPatternPlaying { get; private set; }
    #endregion

    private Collider2D _target;
    private BlackboardVariable<Transform> _targetBt;
    private BlackboardVariable<BossActionType> _actBt;

    private BossActionType _prevAction = BossActionType.IDLE;
    private BossActionType _playingPattern;
    private Coroutine _patternRoutine;
    private bool _holdBattle;
    
    private readonly Dictionary<BossActionType, float> _nextReadyTime = new();

    protected virtual void Awake()
    {
        MoveCompo = GetComponent<BossMover>();
        RenderCompo = GetComponentInChildren<BossRenderer>();
        HealthCompo = GetComponent<BossHealth>();
        BT = GetComponent<BehaviorGraphAgent>();
        HitFeedback = GetComponentInChildren<FeedbackPlayer>();

        HealthCompo.Init(_hp);
    }

    protected virtual void Start()
    {
        BT.SetVariableValue("DetectRange", _detectRange);
        BT.SetVariableValue("AttackRange", _attackRange);

        BT.GetVariable("Target", out _targetBt);
        BT.GetVariable("BossAct", out _actBt);

        HealthCompo.OnDead += HandleDead;
        HealthCompo.OnHit += HandleHit;

        if (!_holdBattle) StartBattle();
    }

    // 연출 중 IDLE 유지
    public void HoldBattle()
    {
        _holdBattle = true;
        GetComponent<BehaviorGraphAgent>().enabled = false;
    }

    public virtual void StartBattle()
    {
        _holdBattle = false;
        BT.enabled = true;

        foreach (BossActionType pattern in patterns)
        {
            if (pattern != BossActionType.ATTACK)
                StartCool(pattern);
        }
    }

    protected virtual void OnDestroy()
    {
        if (HealthCompo != null)
        {
            HealthCompo.OnDead -= HandleDead;
            HealthCompo.OnHit -= HandleHit;
        }
    }

    protected virtual void Update()
    {
        if (IsDead)
        {
            if (_actBt != null && _actBt.Value != BossActionType.DEAD)
                _actBt.Value = BossActionType.DEAD;
            return;
        }

        if (_holdBattle) return;

        _target = GetTarget();
        if (_targetBt != null)
            _targetBt.Value = Target;
        
        if (_target != null && !IsPatternPlaying)
            RenderCompo.Flip(_target.transform.position);
        
        BossActionType cur = CurAction;
        if (cur != _prevAction)
        {
            if (cur != BossActionType.CHASE)
                MoveCompo.StopMove();
            _prevAction = cur;
        }
    }

    private Collider2D GetTarget()
    {
        return Physics2D.OverlapCircle(transform.position, _detectRange, _targetLayer);
    }

    #region 상태 전환
    public void ChangeAction(BossActionType next)
    {
        if (IsDead && next != BossActionType.DEAD) return;
        if (_actBt != null) _actBt.Value = next;
    }

    protected virtual void HandleHit(int damage)
    {
        if (HitFeedback != null) HitFeedback.PlayFeedback();
    }

    private void HandleDead()
    {
        StopPattern();
        MoveCompo.StopMove();

        _target = null;
        if (_targetBt != null) _targetBt.Value = null;

        ChangeAction(BossActionType.DEAD);
        
        BT.Restart();
    }
    #endregion

    #region 패턴 실행 
    public void PlayPattern(BossActionType pattern)
    {
        StopPattern();
        MoveCompo.StopMove();
        StartCool(pattern);

        _playingPattern = pattern;
        IsPatternPlaying = true;
        _patternRoutine = StartCoroutine(PatternWrapper(pattern));
    }

    public void StopPattern()
    {
        if (!IsPatternPlaying) return;

        if (_patternRoutine != null) StopCoroutine(_patternRoutine);
        _patternRoutine = null;
        IsPatternPlaying = false;

        OnPatternCanceled(_playingPattern);
    }

    private IEnumerator PatternWrapper(BossActionType pattern)
    {
        yield return GetPatternRoutine(pattern);

        _patternRoutine = null;
        IsPatternPlaying = false;
    }
    
    protected virtual IEnumerator GetPatternRoutine(BossActionType pattern)
    {
        switch (pattern)
        {
            case BossActionType.ATTACK: return AttackRoutine();
            case BossActionType.SPATTACK1: return SpAttack1Routine();
            case BossActionType.SPATTACK2: return SpAttack2Routine();
            case BossActionType.SPATTACK3: return SpAttack3Routine();
            case BossActionType.SPATTACK4: return SpAttack4Routine();
            case BossActionType.CHARGE: return ChargeRoutine();
            case BossActionType.DEAD: return DeadRoutine();
            default: return DefaultRoutine(pattern);
        }
    }
    #endregion

    #region 패턴 내용
    
    protected virtual IEnumerator AttackRoutine() => DefaultRoutine(BossActionType.ATTACK);
    protected virtual IEnumerator SpAttack1Routine() => DefaultRoutine(BossActionType.SPATTACK1);
    protected virtual IEnumerator SpAttack2Routine() => DefaultRoutine(BossActionType.SPATTACK2);
    protected virtual IEnumerator SpAttack3Routine() => DefaultRoutine(BossActionType.SPATTACK3);
    protected virtual IEnumerator SpAttack4Routine() => DefaultRoutine(BossActionType.SPATTACK4);
    protected virtual IEnumerator ChargeRoutine() => DefaultRoutine(BossActionType.CHARGE);
    
    protected virtual IEnumerator DeadRoutine()
    {
        Debug.Log($"[{name}] DEAD");
        yield break;
    }

    protected virtual void OnPatternCanceled(BossActionType pattern) { }

    protected IEnumerator DefaultRoutine(BossActionType pattern)
    {
        Debug.Log($"[{name}] {pattern} 시작");
        yield return new WaitForSeconds(defaultPatternTime);
        Debug.Log($"[{name}] {pattern} 끝");
    }
    #endregion

    #region 패턴 선택 / 쿨타임
    public virtual BossActionType SelectPattern()
    {
        foreach (BossActionType pattern in patterns)
        {
            if (IsCoolReady(pattern))
                return pattern;
        }

        return BossActionType.CHASE;
    }

    public bool IsCoolReady(BossActionType pattern)
    {
        return !_nextReadyTime.TryGetValue(pattern, out float readyTime) || Time.time >= readyTime;
    }

    public void StartCool(BossActionType pattern)
    {
        _nextReadyTime[pattern] = Time.time + GetCoolTime(pattern);
    }
    
    protected virtual float GetCoolTime(BossActionType pattern)
    {
        switch (pattern)
        {
            case BossActionType.ATTACK: return _attackCool;
            case BossActionType.SPATTACK1:
            case BossActionType.SPATTACK2:
            case BossActionType.SPATTACK3:
            case BossActionType.SPATTACK4: return _spAttackCool;
            case BossActionType.CHARGE: return _chargeCool;
            default: return 0f;
        }
    }
    #endregion

    private void OnDrawGizmos()
    {
        if (bossData == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _attackRange);
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _detectRange);
    }
}
