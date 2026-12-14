using System;
using _TevLib.HashDataSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.PJH._01.Script
{
    public enum SkillType
    {
        Area,
        Projectile,
    }

    public enum StatusEffectType
    {
        None,
        Stun,
        Slow
    }

    public enum SpawnPattern
    {
        CasterPosition,
        AroundTarget
    }


    [Serializable]
    public struct OnHitEffect
    {
        public StatusEffectType type;
        public float duration;
        
        [Range(0f, 1f)]
        public float slowAmount;
    }
    
    [CreateAssetMenu(fileName = "SkillDataSO", menuName = "PJH/SO/SkillDataSO")]
    public class SkillDataSO : ScriptableObject
    {
        [Min(0f)] public float maxRadius = 3f;
        
        
        public int skillID;
        public string skillName;
        public SkillType skillType;
        public SpawnPattern spawnPattern = SpawnPattern.CasterPosition;
        [Min(0.01f)] public float targetOffset = 1f;
        public float skillDamage;
        public float coolTime;
        public float castTime;
        public AnimHashSO skillAnimHash;
        public PoolItemSO skillPoolItem;
        public SoundClipSO activationSound;
        public SoundClipSO warningSound;
        public SoundClipSO impactSound;
        public SoundClipSO[] additionalLaunchSounds;
        
        public Material projectileMaterial;

        [Range(1, 32)] public int projectileCount = 1;
        [Range(0f, 180f)] public float projectileSpreadAngle;
        public bool trackTargetDuringCast;
        public bool pierceTargets;
        
        
        
        
        public OnHitEffect[] onHitEffects = System.Array.Empty<OnHitEffect>();
    }
}
