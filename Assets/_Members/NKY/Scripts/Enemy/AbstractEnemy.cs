using System;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.NKY.Scripts.Enemy
{
    public abstract class AbstractEnemy : AbstractAgent
    {
        [SerializeField] private MMF_Player hitFlash;
        
        public AstarMovementModule MoveCompo { get; private set; }
        public AgentWeaponHandler WeaponCompo {get; private set;}
        protected DamageData _damageData = new DamageData(1, Vector2.zero);


        protected override void InitializeModules()
        {
            base.InitializeModules();
            MoveCompo = GetModule<AstarMovementModule>();
            WeaponCompo = GetModule<AgentWeaponHandler>();
<<<<<<< HEAD
            AgentGraphCompo = GetComponent<BehaviorGraphAgent>();
            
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
            
            WeaponCompo.AddWeapon(EnemyData.weaponData);
            WeaponCompo.ChangeWeapon(EnemyData.weaponData.WeaponType);
        }
        

        private void InitStats()
        {
            StatsCompo.Add(StatType.MaxHealth, new StatUnit(EnemyData.maxHealth));
            StatsCompo.Add(StatType.Health, new StatUnit(EnemyData.maxHealth));
            //StatsCompo.Add(StatType., new StatUnit(enemyData.defense)); // ���� ����
            StatsCompo.Add(StatType.Speed, new StatUnit(EnemyData.moveSpeed));
            StatsCompo.Add(StatType.AttackPower, new StatUnit(EnemyData.attack));
            StatsCompo.Add(StatType.AttackSpeed, new StatUnit(EnemyData.attackCooldown));
            
            StatsCompo.TryGetStat(StatType.Speed, out _speedStat);
=======
>>>>>>> parent of 617260c (save)
        }

        protected override void HandleDamageApplied(DamageData dmgData)
        {
            base.HandleDamageApplied(dmgData);

            if (hitFlash == null) return;
            hitFlash.PlayFeedbacks();
        }
    }
}
