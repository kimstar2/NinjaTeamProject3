using _Members.KDH.Scripts.UI;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class MapLoader : MonoBehaviour
    {
        public static MapSettingSOList MapList;

        [Header("Data")]
        [SerializeField] private MapSettingSOList _mapList;
        [field: SerializeField] public MapSettingSO CurrentMapData { get; private set; }
        [SerializeField] private MapGrid normalMapGrid;

        [Header("Components")]
        [SerializeField] private BSPMapGenerator _mapGenerator;
        [SerializeField] private BossMapGenerator _bossMapGenerator;
        [SerializeField] private TilemapGenerator _tilemapGenerator;
        [SerializeField] private MapColliderGenerator _colliderGenerator;
        [SerializeField] private MapObstacleGenerator _obstacleGenerator;
        [SerializeField] private MapSpawnPointer _spawnPointer;
        [SerializeField] private EnemyGenerator _enemyGenerator;
        [SerializeField] private ElevatorGenerator _elevatorGenerator;
        [field: SerializeField] public EnemyList EnemyList { get; private set; }
        [SerializeField] private MapPathBaker _pathBaker;
        [SerializeField] private UpdateMinimapUI minimapUIUpdater;
        [SerializeField] private BossUI bossUI;

        private void Start()
        {
            MapList = _mapList;
            MapLoad(CurrentMapData);
        }

        private void Initalize()
        {
            _mapGenerator.Init(CurrentMapData);
            _tilemapGenerator.Init(CurrentMapData.mapTileData);
            _enemyGenerator.Init(CurrentMapData.mapEnemyData, _mapGenerator);
            _obstacleGenerator.Init(_enemyGenerator, _mapGenerator, CurrentMapData.mapObstacleData, _tilemapGenerator);
        }

        private void MapGenerate(MapSettingSO mapData)
        {
            if (mapData.mapType == MapType.enemyStage)
            {
                bossUI.ActiveBossUI(false);
                _bossMapGenerator.DestroyAnother();
                _mapGenerator.GenerateMap();
                _tilemapGenerator.ClearAllTiles();
                _obstacleGenerator.GenerateObstables();
                _tilemapGenerator.GenerateTiles(_mapGenerator);
                _spawnPointer.PlayerSpawn(_mapGenerator);
                _enemyGenerator.SpawnEnemies(_mapGenerator);
                _colliderGenerator.SetCollider();
                _enemyGenerator.ApplyMap(_tilemapGenerator);
                _pathBaker.MapBake(normalMapGrid.ground, normalMapGrid.wall, normalMapGrid.obstacle);
            }
            else if (mapData.mapType == MapType.bossStage)
            {
                _tilemapGenerator.ClearAllTiles();
                _bossMapGenerator.GenerateMap(CurrentMapData);
                _obstacleGenerator.DestroyObstacles();
                _spawnPointer.PlayerSpawn();
                _spawnPointer.BossSpawn(CurrentMapData);
                bossUI.ActiveBossUI(true);
                _pathBaker.MapBake(BossMap.s_groundTile, BossMap.s_wallTile, BossMap.s_obstacleTile);
            }

            _enemyGenerator.DestroyAllGhost();
        }

        private void ConnectEnemy()
        {
            EnemyList.AddEnemis(_enemyGenerator.EnemyBTs);
            _elevatorGenerator.GetEnemyList(EnemyList);
            EnemyList.EnemyAllSubscribe(_elevatorGenerator, _mapGenerator);
        }

        private void UpdateUI()
        {
            minimapUIUpdater.UpdateMinimap(CurrentMapData.mapType);
        }

        public void MapLoad(MapSettingSO mapData)
        {
            CurrentMapData = mapData;
            Initalize();
            MapGenerate(mapData);
            ConnectEnemy();
            UpdateUI();
        }
    }
}
