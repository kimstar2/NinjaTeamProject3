<<<<<<< HEAD
<<<<<<< HEAD
using System.Threading;
using _Members.NKY.Scripts.Enemy;
using System;
=======
﻿using System.Threading;
>>>>>>> parent of 7f4332f (Enemy and Feedback)
=======
﻿using System.Threading;
using _Members.NKY.Scripts.Enemy;
>>>>>>> parent of 450798d (save)
using _Members.PJH._01.Script.Skill;
using _TevLib.ModuleSystem;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.PJH._01.Script
{
    public class SkillModule : MonoModule 
    {
        
        [SerializeField] private SkillDataSO skillData;
        private IPoolingService _poolService;
        public bool CanUseSkill => currentTime >= lastSkillTime + skillData.coolTime;
        public bool IsUsingSkill {get; private set;}
        private float lastSkillTime;
        private float currentTime;
        

        private void Start()
        {
            _poolService = ServiceLocator.GetService<IPoolingService>();
        }

        public void Init(SkillDataSO data)
        {
            skillData = data;
        }

        private void Update()
        {
            currentTime += Time.deltaTime;
        }

        public void Skill()
        {
            if(!CanUseSkill) return;
            
            lastSkillTime = Time.time;
            AbstractSkill skill = _poolService.Pop(skillData.skillPoolItem).GameObject.GetComponent<AbstractSkill>();
            skill.gameObject.transform.position = transform.position;
            
            PrepareSkill(skill);
            skill.UseSkill();
        }

        private void PrepareSkill(AbstractSkill skill)
        {
            skill.transform.position = transform.position;


            if (skill is ProjectileSkill projectile &&
                Owner is AbstractEnemy enemy &&
                enemy.AgentGraphCompo != null &&
                enemy.AgentGraphCompo.BlackboardReference
                    .GetVariableValue<GameObject>("TargetGo", out var target) &&
                target != null)
            {
                projectile.SetDirection(target.transform.position - transform.position);
            }
        }
        

        public async UniTask SkillAsync(CancellationToken token)
        {
            if(!CanUseSkill || IsUsingSkill) return;

            IsUsingSkill = true;
            AbstractSkill skill = _poolService.Pop(skillData.skillPoolItem).GameObject.GetComponent<AbstractSkill>();
            skill.gameObject.transform.position = transform.position;
            
            PrepareSkill(skill);
            await skill.UseSkillAsync(token);
            lastSkillTime = Time.time;
            
            IsUsingSkill = false;
        }

    }
}