using System;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using _Members.PJH._01.Script;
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
        
        protected DamageData _damageData = new DamageData(1, Vector2.zero);
        private ChangeState _myStateEvent;
        
        private StatUnit _speedStat;
        

        protected override void InitializeModules()
        {
            base.InitializeModules();
            StatsCompo = GetModule<AgentStats>();
            MoveCompo = GetModule<AstarMovementModule>();
            WeaponCompo = GetModule<AgentWeaponHandler>();
            AgentGraphCompo = GetComponent<BehaviorGraphAgent>();
            
            if(EnemyData.isElite)
                SkillCompo =  GetModule<SkillModule>();
            
            Init();
        }

        private void Init()
        {
            _myStateEvent = Instantiate(stateEvent);  
            AgentGraphCompo.BlackboardReference.SetVariableValue("StateEvent", _myStateEvent);
            AgentGraphCompo.BlackboardReference.SetVariableValue("DetectRange", EnemyData.detectRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("OutDetectRange", EnemyData.outDetectRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("AttackRange", EnemyData.attackRange);
            AgentGraphCompo.BlackboardReference.SetVariableValue("Cooldown", EnemyData.attackCooldown);

            InitStats();
            
            WeaponCompo.AddWeapon(EnemyData.weaponData.WeaponType, EnemyData.weaponData.Weapon);
            WeaponCompo.ChangeWeapon(EnemyData.weaponData.WeaponType);

            if (EnemyData.isElite && SkillCompo != null)
            {
                SkillCompo.Init(EnemyData.skillData);
            }
        }
        

        private void InitStats()
        {
            StatsCompo.Add(StatType.MaxHealth, new StatUnit(EnemyData.maxHealth));
            StatsCompo.Add(StatType.Health, new StatUnit(EnemyData.maxHealth));
            //StatsCompo.Add(StatType., new StatUnit(enemyData.defense)); // 방어력 세팅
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

        protected virtual void Update()
        {
            if(_speedStat != null)
                MoveCompo.SetSpeed(_speedStat.Value);
        }
    }
}
