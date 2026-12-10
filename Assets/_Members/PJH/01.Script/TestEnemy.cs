using System;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.NKY.Scripts;
using _Members.NKY.Scripts.Enemy;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.PJH._01.Script
{
    public class TestEnemy : AbstractEnemy
    {
        [SerializeField] private ChangeState stateEvent;
        [SerializeField] private Transform _target;
        
        private ChangeState _myStateEvent;
        
        private BehaviorGraphAgent _agent;
        
        SkillModule _skillModule;

        protected override void InitializeModules()
        {
            base.InitializeModules();
            _skillModule = GetModule<SkillModule>();
            _agent = GetComponent<BehaviorGraphAgent>();
            
            _myStateEvent = Instantiate(stateEvent);  
            _agent.BlackboardReference.SetVariableValue("StateEvent", _myStateEvent);
        }

        protected override void HandleDead()
        {
            Debug.Log("죽음");
        }

        private void Update()
        {
            if (Keyboard.current.yKey.wasPressedThisFrame && _skillModule.CanUseSkill)
            {
                _skillModule.Skill();

            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                HandleDamageApplied(_damageData);
            }
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                HealthCompo.TakeDamage(5);
                
            }

            if (Keyboard.current.zKey.wasPressedThisFrame)
            {
                WeaponCompo.Attack(new AttackData(_target.position, true));
            }
        }

        public void SetTarget(Transform trm)
        {
            _target = trm;
        }
    }
}