using System;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using _Members.NKY.Scripts.Enemy.Ghost;
using _Members.PJH._01.Script;
using _TevLib.FeedbackSystem;
using MoreMountains.Feedbacks;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.NKY.Scripts.Enemy
{
    public abstract class AbstractEnemy : AbstractAgent
    {
        [field:SerializeField] public EnemyDataSo EnemyData {get; private set;}
        [SerializeField] private MMF_Player hitFlash;
        [SerializeField] private ChangeState stateEvent;
        
        
        public AgentStats StatsCompo { get; private set; }
        public AstarMovementModule MoveCompo { get; private set; }
        public AgentWeaponHandler WeaponCompo {get; private set;}
        public SkillModule SkillCompo {get; private set;}
        public BehaviorGraphAgent AgentGraphCompo {get; private set;}
        public GhostModule GhostCompo {get; private set;}
        public FeedbackPlayer FeedbackCompo {get; private set;}
        private ChangeState _myStateEvent;
        
        private StatUnit _speedStat;

        protected override void InitializeModules()
        {
            base.InitializeModules();
            StatsCompo = GetModule<AgentStats>();
            MoveCompo = GetModule<AstarMovementModule>();
            WeaponCompo = GetModule<AgentWeaponHandler>();
            AgentGraphCompo = GetComponent<BehaviorGraphAgent>();
            FeedbackCompo = GetComponentInChildren<FeedbackPlayer>();
            if (EnemyData.isElite)
            {
                SkillCompo =  GetModule<SkillModule>();
                GhostCompo = GetModule<GhostModule>();
            }

            
            Init();

            HealthCompo.OnHit += Hit;
            SkillCompo.OnStartSkill += AttackCancel;
        }

        private void Init()
        {
            InitializeBlackboard();
            InitStats();
            
            WeaponCompo.AddWeapon(EnemyData.weaponData);
            WeaponCompo.ChangeWeapon(EnemyData.weaponData.WeaponType);

            if (EnemyData.isElite && SkillCompo != null)
            {
                SkillCompo.Init(EnemyData.skillData);
            }
        }

        protected virtual void InitializeBlackboard()
        {
            _myStateEvent = Instantiate(stateEvent);
            AgentGraphCompo.BlackboardReference.SetVariableValue("StateEvent", _myStateEvent);
            AgentGraphCompo.BlackboardReference.SetVariableValue("DetectRange", EnemyData.detectRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("OutDetectRange", EnemyData.outDetectRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("AttackRange", EnemyData.attackRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("Cooldown", EnemyData.attackCooldown);
        }
        

        private void InitStats()
        {
            StatsCompo.Add(StatType.MaxHealth, new StatUnit(EnemyData.maxHealth));
            StatsCompo.Add(StatType.Health, new StatUnit(EnemyData.maxHealth));
            //StatsCompo.Add(StatType., new StatUnit(enemyData.defense)); //          
            StatsCompo.Add(StatType.Speed, new StatUnit(EnemyData.moveSpeed));
            StatsCompo.Add(StatType.AttackPower, new StatUnit(EnemyData.attack));
            StatsCompo.Add(StatType.AttackSpeed, new StatUnit(EnemyData.attackCooldown));
            
            StatsCompo.TryGetStat(StatType.Speed, out _speedStat);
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
<<<<<<< HEAD
            SendState(EnemyState.DEAD);
=======
            ChangeGraphState(EnemyState.DEAD);


            GhostCompo.ChangeData(EnemyData);
            HitBox.HitboxCollider.enabled = false;
            HealthCompo.OnHit -= Hit;
>>>>>>> NKY
        }

        public virtual void SendState(EnemyState state) => _myStateEvent.SendEventMessage(state);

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
    }
}
