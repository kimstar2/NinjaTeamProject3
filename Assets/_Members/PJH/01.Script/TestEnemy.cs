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

        protected override void HandleDead()
        {
            Debug.Log("죽음");
        }

        private void Update()
        {
            if (Keyboard.current.yKey.wasPressedThisFrame && SkillCompo.CanUseSkill)
            {
                SkillCompo.Skill();
            }
        }
    }
}