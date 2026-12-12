<<<<<<< HEAD
﻿using System.Threading;
<<<<<<< HEAD
using _Members.NKY.Scripts.Enemy;
=======
﻿using System;
using System.Threading;
>>>>>>> NKY
=======
>>>>>>> parent of f3f9920 (Merge branch 'base' into KJY)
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

        public event Action OnStartSkill;
        public event Action OnEndSkill;
        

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
            skill.UseSkill();
        }

        public async UniTask SkillAsync(CancellationToken token)
        {
            if(!CanUseSkill || IsUsingSkill) return;

            OnStartSkill?.Invoke();
            IsUsingSkill = true;
            AbstractSkill skill = _poolService.Pop(skillData.skillPoolItem).GameObject.GetComponent<AbstractSkill>();
            skill.gameObject.transform.position = transform.position;
            await skill.UseSkillAsync(token);
            lastSkillTime = Time.time;
            IsUsingSkill = false;
            OnEndSkill?.Invoke();
        }

    }
}