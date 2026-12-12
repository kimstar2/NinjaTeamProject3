using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class MapLoader : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private MapSettingSO _mapData;

        [Header("Components")]
        [SerializeField] private BSPMapGenerator _mapGenerator;
        [SerializeField] private TilemapGenerator _tilemapGenerator;
        [SerializeField] private MapColliderGenerator _colliderGenerator;
        [SerializeField] private MapObstacleGenerator _obstacleGenerator;
        [SerializeField] private MapSpawnPointer _spawnPointer;
        [SerializeField] private EnemyGenerator _enemyGenerator;
        [SerializeField] private ElevatorGenerator _elevatorGenerator;
        [SerializeField] private EnemyList _enemyList;

        private void Start()
        {
            MapLoad();
        }

        private void Initalize()
        {
            _mapGenerator.Init(_mapData);
            _tilemapGenerator.Init(_mapData.mapTileData);
            _enemyGenerator.Init(_mapData.mapEnemyData);
            _obstacleGenerator.Init(_enemyGenerator, _mapGenerator, _mapData.mapObstacleData, _tilemapGenerator);
        }

        private void MapGenerate()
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

        private void ConnectEnemy()
        {
            _enemyList.AddEnemis(_enemyGenerator.EnemyBTs);
            _elevatorGenerator.GetEnemyList(_enemyList);
            _enemyList.EnemyAllSubscribe(_elevatorGenerator, _mapGenerator);
        }

        public void MapLoad()
        {
            Initalize();
            MapGenerate();
            ConnectEnemy();
        }
    }
}
