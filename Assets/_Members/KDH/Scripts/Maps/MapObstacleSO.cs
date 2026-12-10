using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    [CreateAssetMenu(fileName = "MapObstacleSetting", menuName = "KDH/Map/MapObstacleSetting")]
    public class MapObstacleSO : ScriptableObject
    {
        [Min(0)] public int countEachRoom;

        public List<MapObstacleDataSO> obstacles = new List<MapObstacleDataSO>();
    }
}
