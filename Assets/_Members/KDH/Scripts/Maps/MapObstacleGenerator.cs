using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class MapObstacleGenerator : MonoBehaviour
    {
        private EnemyGenerator _enemyGenerator;
        private BSPMapGenerator _mapGenerator;
        [SerializeField] private int countEachRoom;
        [SerializeField] private int offset;
        [SerializeField] private GameObject testObstaclePrefab;

        public void Init(EnemyGenerator enemyGenerator, BSPMapGenerator mapGenerator)
        {
            _enemyGenerator = enemyGenerator;
            _mapGenerator = mapGenerator;
        }

        public void GenerateObstables()
        {
            foreach (var room in _mapGenerator.Rooms)
            {
                var used = new HashSet<Vector2Int>();
                int cnt = 0;
                int tries = 0;
                int maxTries = room.Room.width * room.Room.height;

                while (cnt < countEachRoom && tries++ < maxTries)
                {
                    int x = Random.Range(room.Room.xMin + offset, room.Room.xMax - offset);
                    int y = Random.Range(room.Room.yMin + offset, room.Room.yMax - offset);
                    var cell = new Vector2Int(x, y);

                    if (_enemyGenerator.EnemyPoints.Contains(cell) || _mapGenerator.Walls.Contains(cell)
                        || _mapGenerator.Roads.Contains(cell) || !used.Add(cell))
                        continue;

                    Instantiate(testObstaclePrefab, (Vector3Int)cell, Quaternion.identity);
                    cnt++;
                }
            }

        }
    }
}
