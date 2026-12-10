using System;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.NKY.Scripts;
using _Members.NKY.Scripts.Enemy;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.PJH._01.Script
{
    public class TestEnemy : AbstractEnemy
    {
        [SerializeField] private Transform _target;
        SkillModule _skillModule;
        protected override void InitializeModules()
        {
            base.InitializeModules();
            _skillModule = GetModule<SkillModule>();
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