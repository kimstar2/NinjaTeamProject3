using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    [CreateAssetMenu(fileName = "MapEnemySetting", menuName = "KDH/Map/MapEnemySetting")]
    public class MapEnemySO : ScriptableObject
    {
        [Min(1)] public int spawnLength;
        public List<GameObject> enemies;

        public GameObject GetRandomEnemy()
        {
            int index = Random.Range(0, enemies.Count);
            return enemies[index];
        }
    }
}
