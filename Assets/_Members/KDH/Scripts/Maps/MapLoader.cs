using _Members.KDH.Scripts.UI;
using System.Diagnostics;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class MapLoader : MonoBehaviour
    {
        public static MapSettingSOList MapList;

        [Header("Data")]
        [SerializeField] private MapSettingSOList _mapList;
        [SerializeField] private MapSettingSO _defaultMapData;

        [Header("Components")]
        [SerializeField] private BSPMapGenerator _mapGenerator;
        [SerializeField] private BossMapGenerator _bossMapGenerator;
        [SerializeField] private TilemapGenerator _tilemapGenerator;
        [SerializeField] private MapColliderGenerator _colliderGenerator;
        [SerializeField] private MapObstacleGenerator _obstacleGenerator;
        [SerializeField] private MapSpawnPointer _spawnPointer;
        [SerializeField] private EnemyGenerator _enemyGenerator;
        [SerializeField] private ElevatorGenerator _elevatorGenerator;
        [SerializeField] private EnemyList _enemyList;
        [SerializeField] private UpdateMinimapUI minimapUIUpdater;

        private void Start()
        {
            MapList = _mapList;
            MapLoad(_defaultMapData);
        }

        private void Initalize()
        {
            _mapGenerator.Init(_defaultMapData);
            _tilemapGenerator.Init(_defaultMapData.mapTileData);
            _enemyGenerator.Init(_defaultMapData.mapEnemyData);
            _obstacleGenerator.Init(_enemyGenerator, _mapGenerator, _defaultMapData.mapObstacleData, _tilemapGenerator);
        }

        private void MapGenerate(MapSettingSO mapData)
        {
            if (mapData.mapType == MapType.enemyStage)
            {
                _mapGenerator.GenerateMap();
                _tilemapGenerator.ClearAllTiles();
                _obstacleGenerator.GenerateObstables();
                _tilemapGenerator.GenerateTiles(_mapGenerator);
                _spawnPointer.PlayerSpawn(_mapGenerator);
                _enemyGenerator.SpawnEnemies(_mapGenerator);
                _colliderGenerator.SetCollider();
                _enemyGenerator.ApplyMap(_tilemapGenerator);
            }
            else if (mapData.mapType == MapType.bossStage)
            {
                _bossMapGenerator.GenerateMap(_defaultMapData);
                _spawnPointer.PlayerSpawn();
                _spawnPointer.BossSpawn(_defaultMapData);
            }
        }

        private void ConnectEnemy()
        {
            _enemyList.AddEnemis(_enemyGenerator.EnemyBTs);
            _elevatorGenerator.GetEnemyList(_enemyList);
            _enemyList.EnemyAllSubscribe(_elevatorGenerator, _mapGenerator);
        }

        private void UpdateUI()
        {
            minimapUIUpdater.UpdateMinimap(_defaultMapData.mapType);
        }

        public void MapLoad(MapSettingSO mapData)
        {
            _defaultMapData = mapData;
            Initalize();
            MapGenerate(mapData);
            ConnectEnemy();
            UpdateUI();
        }
    }
}
