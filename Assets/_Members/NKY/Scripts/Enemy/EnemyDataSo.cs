using _Members.JJW._01.Code;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.PJH._01.Script;
using NaughtyAttributes;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "NKY/EnemyData", order = 0)]
    public class EnemyDataSo : ScriptableObject
    {
        [Foldout("Visual")] 
        public Sprite enemySprite;
        
        [Foldout("Types")] 
        public EnemyJobType enemyType;
        [Foldout("Types")] 
        public bool isElite;
        [Foldout("Types"), ShowIf("isElite")] public EliteEnemyElemental eliteElemental;
        
        [Foldout("Stats")]
        public float maxHealth;
        [Foldout("Stats")]
        public float defense;
        [Foldout("Stats")]
        public float moveSpeed;
        [Foldout("Stats")]
        public float attack;
        [Foldout("Stats")]
        public float attackRange;
        [Foldout("Stats")]
        public float attackCooldown;

        [Foldout("Weapons")]
        public WeaponDataSO weaponData;
        
        [ShowIf("isElite"), Foldout("Skills")]
        public SkillDataSO skillData;
        
        [ShowIf("isElite"), Foldout("Skills")]
        public PlayerSkills playerSkillPrefab;
        public bool CanStealSkill => isElite && playerSkillPrefab != null;
        
        
            
        [Foldout("AI")] 
        public float detectRange;
        [Foldout("AI"), MinValue("detectRange")] public float outDetectRange;
    }
}