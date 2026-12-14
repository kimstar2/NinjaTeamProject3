using _Members.KJY._01.Scripts.Player;
using _Members.NKY.Scripts.Enemy;
using _Members.NKY.Scripts.Enemy.Ghost;
using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class EnemyGenerator : MonoBehaviour
    {
        private int _spawnLength;
        private MapEnemySO _data;
        private BSPMapGenerator _mapGenerator;
        private readonly List<BehaviorGraphAgent> _enemyBTs = new List<BehaviorGraphAgent>();
        private readonly List<Vector2Int> _enemyPoints = new List<Vector2Int>();

        //[SerializeField] private PoolItemSO enemyPrefab;
        [SerializeField] private EnemyDataListSo so;
        [SerializeField, Range(0f, 1f)] private float eliteChance = 0.25f;
        private readonly List<EnemyDataSo> _regularEnemies = new();
        private readonly List<EnemyDataSo> _eliteEnemies = new();

        public IReadOnlyList<BehaviorGraphAgent> EnemyBTs => _enemyBTs;
        public IReadOnlyList<Vector2Int> EnemyPoints => _enemyPoints;

        public void Init(MapEnemySO data, BSPMapGenerator mapGenerator)
        {
            _data = data;
            _spawnLength = data.spawnLength;
            _mapGenerator = mapGenerator;
        }

        public void SpawnEnemies(BSPMapGenerator mapGenerator)
        {
            _enemyPoints.Clear();
            _enemyBTs.Clear();
            _regularEnemies.Clear();
            _eliteEnemies.Clear();
            foreach (var enemy in so.dataList)
            {
                if (enemy == null) continue;
                (enemy.isElite ? _eliteEnemies : _regularEnemies).Add(enemy);
            }

            if (_regularEnemies.Count + _eliteEnemies.Count == 0)
            {
                Debug.LogError("Map has no enemy data.", this);
                return;
            }
            SpawnPointGenerator(mapGenerator.RootNode, _spawnLength);
        }

        public void DestroyAllGhost()
        {
            var ghosts = FindObjectsByType<Ghost>(FindObjectsSortMode.None);

            foreach (var i in ghosts)
            {
                Destroy(i.gameObject);
            }
        }

        private void SpawnPointGenerator(BSPNode node, int length)
        {
            if (node == null) return;

            if (node.LeftNode == null && node.RightNode == null && _mapGenerator.Rooms[_mapGenerator.Rooms.Count - 1] != node)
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
                        var testEnemy = enemy.GetComponent<AbstractEnemy>();
                        testEnemy.SetEnemy(GetRandomEnemyData());
                        _enemyBTs.Add(enemy.GetComponent<BehaviorGraphAgent>());
                        _enemyPoints.Add(new Vector2Int((int)enemy.transform.position.x, (int)enemy.transform.position.y));
                    }
                }

                //IPoolingService pool = ServiceLocator.GetService<IPoolingService>();

                //for (int x = node.Room.xMin + halfWidth / 2; x < node.Room.xMax - halfWidth / 2; x += stepX)
                //{
                //    for (int y = node.Room.yMin + halfHeight / 2; y < node.Room.yMax - halfHeight / 2; y += stepY)
                //    {
                //        var enemy = pool.Pop(enemyPrefab);

                //        enemy.GameObject.transform.position = new Vector3(x + 0.5f, y + 0.5f, 0f);
                //        _enemyBTs.Add(enemy.GameObject.GetComponent<BehaviorGraphAgent>());
                //        _enemyPoints.Add(new Vector2Int(x, y));
                //    }
                //}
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

        private EnemyDataSo GetRandomEnemyData()
        {
            bool elite = _regularEnemies.Count == 0 ||
                         (_eliteEnemies.Count > 0 && UnityEngine.Random.value < eliteChance);
            var group = elite ? _eliteEnemies : _regularEnemies;
            return group[UnityEngine.Random.Range(0, group.Count)];
        }

        public void ApplyMap(TilemapGenerator tileMapGenerator)
        {
            foreach (var enemy in EnemyBTs)
            {
                enemy.BlackboardReference.GetVariable("TargetGo", out BlackboardVariable<GameObject> targetGO);
                targetGO.Value = FindFirstObjectByType<PlayerController>().gameObject;
            }
        }
    }
}
