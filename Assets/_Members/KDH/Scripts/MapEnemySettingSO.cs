using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts
{
    [CreateAssetMenu(fileName = "MapEnemySetting", menuName = "KDH/Map/MapEnemySetting")]
    public class MapEnemySettingSO : ScriptableObject
    {
        public List<GameObject> enemies;
    }
}
