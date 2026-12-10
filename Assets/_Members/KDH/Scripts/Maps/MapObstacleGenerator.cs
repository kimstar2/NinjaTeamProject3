using _Members.KDH.Scripts.Maps;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class MapObstacleGenerator : MonoBehaviour
    {
        private int enemyTestSize = 1; // 적들이 자신의 사이즈를 가져기
        private EnemyGenerator _enemyGenerator;
        private BSPMapGenerator _mapGenerator;
        private List<GameObject> _obstacles = new List<GameObject>();
        private MapObstacleSO _mapObstacleData;

        public void Init(EnemyGenerator enemyGenerator, BSPMapGenerator mapGenerator, MapObstacleSO mapObstacleData)
        {
            _enemyGenerator = enemyGenerator;
            _mapGenerator = mapGenerator;
            _mapObstacleData = mapObstacleData;
        }

        public void GenerateObstables()
        {
            DestroyObstacles();

            foreach (var room in _mapGenerator.Rooms)
            {
                if (room.LeftNode != null || room.RightNode != null) continue;

                var used = new HashSet<Vector2Int>();
                int cnt = 0, tries = 0;
                int maxTries = room.Room.width * room.Room.height * 2;
                
                while (cnt < _mapObstacleData.countEachRoom && tries++ < maxTries)
                {
                    MapObstacleDataSO data = RandomGetObstacle();
                    int w = data.width;
                    int h = data.height;

                    int minX = room.Room.xMin, maxX = room.Room.xMax - w;
                    int minY = room.Room.yMin, maxY = room.Room.yMax - h;

                    if (maxX < minX || maxY < minY) continue;

                    var cell = new Vector2Int(Random.Range(minX, maxX + 1), Random.Range(minY, maxY + 1));

                    if (!CanInstall(cell, w, h, used)) continue;

                    for (int dx = 0; dx < w; dx++)
                    {
                        for (int dy = 0; dy < h; dy++)
                        {
                            used.Add(new Vector2Int(cell.x + dx, cell.y + dy));
                        }
                    }

                    var obj = Instantiate(data.go, new Vector3(cell.x + w / 2f, cell.y + h / 2f, 0), Quaternion.identity);

                    _obstacles.Add(obj);

                    cnt++;
                }
            }
        }

        private MapObstacleDataSO RandomGetObstacle()
        {
            int index = Random.Range(0, _mapObstacleData.obstacles.Count);
            return _mapObstacleData.obstacles[index];
        }

        private void DestroyObstacles()
        {
            foreach (var obj in _obstacles)
            {
                Destroy(obj);
            }

            _obstacles.Clear();
        }

        private bool CanInstall(Vector2Int origin, int w, int h, HashSet<Vector2Int> used)
        {
            for (int dx = 0; dx < w; dx++)
            {
                for (int dy = 0; dy < h; dy++)
                {
                    var c = new Vector2Int(origin.x + dx, origin.y + dy);
                    if (used.Contains(c) || _mapGenerator.Walls.Contains(c) || _mapGenerator.Roads.Contains(c))
                        return false;
                }
            }

            for (int dx = -enemyTestSize; dx < w + enemyTestSize; dx++)
            {
                for (int dy = -enemyTestSize; dy < h + enemyTestSize; dy++)
                {
                    if (_enemyGenerator.EnemyPoints.Contains(new Vector2Int(origin.x + dx, origin.y + dy)))
                        return false;
                }
            }

            return true;
        }
    }
}
