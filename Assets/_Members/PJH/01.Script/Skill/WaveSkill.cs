using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace _Members.PJH._01.Script.Skill
{
    public class WaveSkill : AbstractSkill
    {
        [SerializeField] private MMF_Player impactShake;
        

        public override void UseSkill()
        {
            base.UseSkill();
            PlayImpactShake();
        }

        private void PlayImpactShake()
        {
            impactShake.PlayFeedbacks();
        }





    }
}