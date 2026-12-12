using UnityEngine;

namespace _Members.CJY.Scripts
{
    [CreateAssetMenu(fileName = "BossType", menuName = "CJY/BossType", order = 0)]
    public class BossDataSO : ScriptableObject
    {
        [Header("Info")]
        public string Name;
        public string Desc;
        public LayerMask AttackTarget;
        
        [Header("Stats")]
        public int HP;
        public float Speed;
        public float DetectRange;
        public float AttackRange;
        public float AttackPower;
        public float PatternCool;
    }
}