using UnityEngine;

namespace _Members.KDH.Scripts.Maps
{
    [CreateAssetMenu(fileName = "ObstacleData", menuName = "KDH/Map/Obstacle Data", order = 0)]
    public class MapObstacleDataSO : ScriptableObject
    {
        public int width;
        public int height;
        public GameObject go;
    }
}
