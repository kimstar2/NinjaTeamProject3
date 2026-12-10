using _Members.KJY._01.Scripts.Player;
using _TevLib.TileAstar;
using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class EnemyGenerator : MonoBehaviour
    {
        private int _spawnLength;
        private MapEnemySO _data;
        private PathBaker _enemyPathBaker;
        private readonly List<PJH._01.Script.TestEnemy> _enemies = new List<PJH._01.Script.TestEnemy>();
        private readonly List<PathBaker> _astarBakers = new List<PathBaker>();
        private readonly List<Vector2Int> _enemyPoints = new List<Vector2Int>();
        public IReadOnlyList<PJH._01.Script.TestEnemy> Enemies => _enemies;
        public IReadOnlyList<PathBaker> AstarBakers => _astarBakers;
        public IReadOnlyList<Vector2Int> EnemyPoints => _enemyPoints;
        

        public void Init(MapEnemySO data)
        {
            _data = data;
            _spawnLength = data.spawnLength;
        }

        public void SpawnEnemies(BSPMapGenerator mapGenerator)
        {
            _enemyPoints.Clear();
            SpawnPointGenerator(mapGenerator.RootNode, _spawnLength);
        }

        private void SpawnPointGenerator(BSPNode node, int length)
        {
            if (node == null) return;

            if (node.LeftNode == null && node.RightNode == null)
            {
                int count = Mathf.Max(1, (int)Mathf.Sqrt(length));
                int stepX = Mathf.Max(1, node.Room.width / 2 / count);
                int stepY = Mathf.Max(1, node.Room.height / 2 / count);

                int halfWidth = node.Room.width / 2;
                int halfHeight = node.Room.height / 2;

                for (int x = node.Room.xMin + halfWidth / 2; x < node.Room.xMax - halfWidth / 2; x += stepX)
                {
                    for (int y = node.Room.yMin + halfHeight / 2; y < node.Room.yMax - halfHeight / 2; y += stepY)
                    {
                        var enemy = Instantiate(GetRandomEnemy(), new Vector2(x, y), Quaternion.identity);
                        _enemies.Add(enemy.GetComponent<PJH._01.Script.TestEnemy>());
                        _astarBakers.Add(enemy.GetComponentInChildren<PathBaker>());
                        _enemyPoints.Add(new Vector2Int((int)enemy.transform.position.x, (int)enemy.transform.position.y));
                    }
                }
            }
            else
            {
                SpawnPointGenerator(node.LeftNode, length);
                SpawnPointGenerator(node.RightNode, length);
            }
        }

        private GameObject GetRandomEnemy()
        {
            int index = Random.Range(0, _data.enemies.Count);

            return _data.enemies[index];
        }

        public void ApplyMap(TilemapGenerator tileMapGenerator)
        {
            foreach (var enemy in AstarBakers)
            {
                enemy.GroundMap = tileMapGenerator.FloorTilemap;
                enemy.ObstaclesMap = tileMapGenerator.WallTilemap;
                _enemyPathBaker = enemy;
            }

            _enemyPathBaker.BakeMap();

            foreach (var enemy in Enemies)
            {
                enemy.SetTarget(FindFirstObjectByType<PlayerController>().transform);
            }
        }
    }
}
