using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    [CreateAssetMenu(fileName = "MapSetting", menuName = "KDH/Map/MapSetting")]
    public class MapSettingSO : ScriptableObject
    {
        [Header("Generate Settings")]
        public MapType mapType;
        public int minNodeSize;
        public int mapWidth;
        public int mapHeight;
        public int mapDepth;
        public int roadDepth;
        [Min(0.3f)] public float splitMinRatio;
        [Range(0, 0.5f)] public float minRandomSize = default;
        [Range(0.5f, 1)] public float maxRandomSize = 0.5f;
        public GameObject bossMap;

        [Header("Seed Settings")]
        public int seed;
        public bool useRandomSeed;

        [Header("Boss Settings")]
        public GameObject boss;

        [Header("Details")]
        public MapTileSO mapTileData;
        public MapEnemySO mapEnemyData;
        public MapObstacleSO mapObstacleData;
    }
}
