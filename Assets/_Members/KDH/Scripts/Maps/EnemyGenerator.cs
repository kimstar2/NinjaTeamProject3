using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class EnemyGenerator : MonoBehaviour
    {
        public List<TestEnemy> Enemies { get; private set; } = new List<TestEnemy>();
        private readonly List<Vector2Int> _enemyPoints = new List<Vector2Int>();
        public IReadOnlyList<Vector2Int> EnemyPoints => _enemyPoints;
        
        private MapEnemySO _data;
        private int _spawnLength;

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
                        Enemies.Add(enemy.GetComponent<TestEnemy>());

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
            int index = UnityEngine.Random.Range(0, _data.enemies.Count);

            return _data.enemies[index];
        }
    }
}
