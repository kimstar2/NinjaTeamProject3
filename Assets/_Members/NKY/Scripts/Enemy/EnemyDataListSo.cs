using System.Collections.Generic;
using UnityEngine;

namespace _Members.NKY.Scripts.Enemy
{
    [CreateAssetMenu(fileName = "FILENAME", menuName = "MENUNAME", order = 0)]
    public class EnemyDataListSo : ScriptableObject
    {
        public List<EnemyDataSo> dataList;
    }
}