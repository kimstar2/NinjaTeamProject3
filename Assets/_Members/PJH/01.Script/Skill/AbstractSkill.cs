using System;
using System.Threading;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.PJH._01.Script.Skill
{
    public abstract class AbstractSkill : MonoBehaviour, IPoolable
    {
        [Header("Skill Info")]
        [field:SerializeField] public SkillDataSO SkillData { get; private set; }
        [field: SerializeField] public PoolItemSO Item {get; private set;} 
        
        protected Animator animator;
        
        [Header("Radius Color")]
        [field: SerializeField] public Color BaseColor {get; private set;}
        [field: SerializeField] public Color MaxColor {get; private set;}

        private bool isSkillEnd;
        
        protected virtual void Awake()
        {
            animator = GetComponent<Animator>();
        }

        public virtual void UseSkill()
        {
            //IPoolable skill = ServiceLocator.GetService<IPoolingService>().Pop(Item);
            //skill.GameObject.transform.SetPositionAndRotation(transform.position, transform.rotation);

            SkillAnimation();

        }

        public virtual async UniTask UseSkillAsync(CancellationToken token)
        {
            isSkillEnd = false;
            SkillAnimation();
            await UniTask.Yield(PlayerLoopTiming.Update, token);
            await UniTask.WaitUntil(() => isSkillEnd, cancellationToken: token);
        }

        public GameObject GameObject => gameObject;
        public void ResetItem()
        {
        }
        
        public virtual void EndDestroy()
        {
            ServiceLocator.GetService<IPoolingService>().Push(this);
        }

        public void SkillAnimation()
        {
            animator.Play(SkillData.skillAnimHash.HashValue);
        }
        
        public void EndSkillAnimation()
        {
            isSkillEnd = true;
        }
    }
}