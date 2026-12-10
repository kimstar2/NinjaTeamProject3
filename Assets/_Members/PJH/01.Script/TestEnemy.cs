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

        protected override void Update()
        {
            base.Update();
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                HandleDamageApplied(_damageData);
            }
        }
    }
}