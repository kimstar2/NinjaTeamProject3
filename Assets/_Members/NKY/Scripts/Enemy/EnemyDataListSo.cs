using System.Collections.Generic;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy
{
    [CreateAssetMenu(fileName = "EnemyList", menuName = "NKY/EnemyList", order = 0)]
    public class EnemyDataListSo : ScriptableObject
    {
        public List<EnemyDataSo> dataList;
    }
}