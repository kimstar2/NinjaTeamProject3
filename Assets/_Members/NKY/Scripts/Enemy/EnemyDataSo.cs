using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.PJH._01.Script;
using NaughtyAttributes;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "NKY/EnemyData", order = 0)]
    public class EnemyDataSo : ScriptableObject
    {
        [Header("Types")] 
        public EnemyJobType enemyType;
        public bool isElite;
        [ShowIf("isElite")] public EliteEnemyElemental eliteElemental;
        
        [Header("Stats")]
        public float maxHealth;

        public float defense;
        
        public float moveSpeed;
        
        public float attack;
        public float attackRange;
        public float attackCooldown;

        [Header("Weapons")]
        public WeaponDataSO weaponData;
        
        [ShowIf("isElite"), Header("Skills")]
        public SkillDataSO skillData;

        [Header("AI")] 
        public float detectRange;
        [MinValue("detectRange")] public float outDetectRange;
    }
}