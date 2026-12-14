using System;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using _Members.KJY._01.Scripts.Utils;
using _Members.NKY.Scripts.Enemy.Ghost;
using _Members.PJH._01.Script;
using _TevLib.FeedbackSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using DG.Tweening;
using MoreMountains.Feedbacks;
using Unity.Behavior;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy
{
    public abstract class AbstractEnemy : AbstractAgent, IPoolable
    {
        [field:SerializeField] public EnemyDataSo EnemyData {get; private set;}
        [SerializeField] private MMF_Player hitFlash;
        [SerializeField] private ChangeState stateEvent;
        
        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;
        
        public SpriteRenderer Sr { get; private set; }
        
        
        public AgentStats StatsCompo { get; private set; }
        public AstarMovementModule MoveCompo { get; private set; }
        public AgentWeaponHandler WeaponCompo {get; private set;}
        public SkillModule SkillCompo {get; private set;}
        public BehaviorGraphAgent AgentGraphCompo {get; private set;}
        public GhostModule GhostCompo {get; private set;}
        public FeedbackPlayer FeedbackCompo {get; private set;}
        private ChangeState _myStateEvent;
        
        private StatUnit _speedStat;
        private Sprite _defaultSprite;
        private float _visibleAlpha;
        private Tween _deathFade;
        private static readonly TweenMotion DeathFade = new() { dur = 0.8f, ease = Ease.OutQuad };

        protected override void AfterInitializeModules()
        {
            base.AfterInitializeModules();
            
            HealthCompo.OnHit += Hit;
            if (SkillCompo != null)
                SkillCompo.OnStartSkill += AttackCancel;
        }

        protected override void InitializeModules()
        {
            base.InitializeModules();
            StatsCompo = GetModule<AgentStats>();
            MoveCompo = GetModule<AstarMovementModule>();
            WeaponCompo = GetModule<AgentWeaponHandler>();
            AgentGraphCompo = GetComponent<BehaviorGraphAgent>();
            FeedbackCompo = GetComponentInChildren<FeedbackPlayer>();
            Sr = GetComponentInChildren<SpriteRenderer>();
            
            _defaultSprite = Sr.sprite;
            _visibleAlpha = Sr.color.a;
            SkillCompo = GetModule<SkillModule>();
            GhostCompo = GetModule<GhostModule>();

            Init();
        }

        public void SetEnemy(EnemyDataSo data)
        {
            EnemyData = data;
            Init();
        }

        protected virtual void Init()
        {
            _myStateEvent = Instantiate(stateEvent);  
            AgentGraphCompo.BlackboardReference.SetVariableValue("StateEvent", _myStateEvent);
            AgentGraphCompo.BlackboardReference.SetVariableValue("DetectRange", EnemyData.detectRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("OutDetectRange", EnemyData.outDetectRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("AttackRange", EnemyData.attackRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("Cooldown", EnemyData.attackCooldown);

            InitStats();
            
            if (!WeaponCompo.Weapons.ContainsKey(EnemyData.weaponData.WeaponType))
                WeaponCompo.AddWeapon(EnemyData.weaponData);
            WeaponCompo.ChangeWeapon(EnemyData.weaponData.WeaponType);

            if (SkillCompo != null)
            {
                SkillCompo.Init(EnemyData.isElite ? EnemyData.skillData : null);
            }

            Sr.sprite = EnemyData.enemySprite != null ? EnemyData.enemySprite : _defaultSprite;
        }
        

        private void InitStats()
        {
            if(StatsCompo.TryGetStat(StatType.MaxHealth, out StatUnit maxHealthStat))
                maxHealthStat.baseValue = EnemyData.maxHealth;
            if(StatsCompo.TryGetStat(StatType.Health, out StatUnit healthStat))
                healthStat.baseValue = EnemyData.maxHealth;
            if(StatsCompo.TryGetStat(StatType.Speed, out _speedStat))
                _speedStat.baseValue = EnemyData.moveSpeed;
            if(StatsCompo.TryGetStat(StatType.AttackSpeed, out StatUnit attackSpeedStat))
                attackSpeedStat.baseValue = EnemyData.attackCooldown;
            if(StatsCompo.TryGetStat(StatType.AttackPower, out StatUnit attackPowerStat))
                attackPowerStat.baseValue = EnemyData.attack;
        }

        protected override void HandleDamageApplied(DamageData dmgData)
        {
            base.HandleDamageApplied(dmgData);

            if (hitFlash == null) return;
            hitFlash.PlayFeedbacks();
        }
        
        protected override void HandleDead()
        {
            base.HandleDead();
            ChangeGraphState(EnemyState.DEAD);

            
            HitBox.HitboxCollider.enabled = false;
            if (EnemyData.CanStealSkill && GhostCompo != null)
                GhostCompo.SpawnGhost(EnemyData, Sr);

            _deathFade = Sr.DOFade(0f, DeathFade.dur)
                .SetEase(DeathFade.ease)
                .SetLink(gameObject)
                .OnComplete(() =>
                {
                    _deathFade = null;
                    ServiceLocator.GetService<IPoolingService>()?.Push(this);
                });
        }

        private void OnDisable()
        {
            _deathFade?.Kill();
            _deathFade = null;
        }

        protected virtual void Update()
        {
            if(_speedStat != null)
                MoveCompo.SetSpeed(_speedStat.Value);
        }
        
        private void Hit(DamageData data)
        {
            AgentGraphCompo.BlackboardReference.GetVariableValue("EnemyState",
                out EnemyState currentState);
            
            if(currentState == EnemyState.SKILL)
                return;

            FeedbackCompo?.SetKnockback(data.Direction, data.Damage);
            ChangeGraphState(EnemyState.HIT);
            AttackCancel();
        }

        private void AttackCancel()
        {
            if (WeaponCompo.CurrentWeapon.TryGetComponent(out IAsyncWeapon asyncWeapon))
            {
                asyncWeapon.CancelToken();
            }
        }

        private void ChangeGraphState(EnemyState state)
        {
            AgentGraphCompo.BlackboardReference.SetVariableValue("EnemyState", state);
            AgentGraphCompo.BlackboardReference.GetVariableValue("EnemyState",
                out EnemyState currentState);
            AgentGraphCompo.BlackboardReference.GetVariableValue("StateEvent", out ChangeState evt);
            evt.SendEventMessage(currentState);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            HealthCompo.OnHit -= Hit;
            if (SkillCompo != null)
                SkillCompo.OnStartSkill -= AttackCancel;
        }


        public void ResetItem()
        {
            IsDead = false;
            Color color = Sr.color;
            color.a = _visibleAlpha;
            Sr.color = color;
            Init();
            HitBox.HitboxCollider.enabled = true;
            ChangeGraphState(EnemyState.IDLE);
        }
    }
}