using _Members.KJY._01.Scripts.Player;
using _TevLib.TileAstar;
using Cysharp.Threading.Tasks;
using Unity.Behavior;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class BossEnemySpawner : MonoBehaviour
    {
        private MapLoader _mapLoader;
        private PathBaker _enemyPathBaker;

        [SerializeField] private float waveDelay;
        [SerializeField] private float spawnDelay;
        [SerializeField] private int enemyCount;
        [SerializeField] private Transform[] spawner;

        private void Start()
        {
            _mapLoader = transform.root.GetComponentInChildren<MapLoader>();
            StartEnemyWave().Forget();
        }

        private async UniTaskVoid StartEnemyWave()
        {
            while (true) // 보스 생존 유무에 따라 소환하게 변경해야 함
            {
                await SpawnEnemyAsync();
                await UniTask.WaitForSeconds(waveDelay);
# if UNITY_EDITOR
                Debug.Log("적 등장");
# endif
            }

# if UNITY_EDITOR
            Debug.Log("웨이브 끝");
# endif
        }

        private async UniTask SpawnEnemyAsync()
        {
            while (true) // 보스 생존 유무에 따라 소환하게 변경해야 함
            {
                for (int i = 0; i < enemyCount; i++)
                {
                    await UniTask.WaitForSeconds(spawnDelay);

                    for (int j = 0; j < spawner.Length; j++)
                    {
                        var entity = Instantiate(_mapLoader.CurrentMapData.mapEnemyData.GetRandomEnemy(), spawner[i].position, Quaternion.identity);

                        entity.GetComponent<BehaviorGraphAgent>().BlackboardReference.GetVariable("TargetGo", out BlackboardVariable<GameObject> targetGO);
                        targetGO.Value = FindFirstObjectByType<PlayerController>().gameObject;

                        var pathBaker = entity.GetComponentInChildren<PathBaker>();
                        pathBaker.GroundMap = BossMap.s_groundTile;
                        pathBaker.WallMap = BossMap.s_wallTile;
                        pathBaker.ObstaclesMap = BossMap.s_obstacleTile;

                        _enemyPathBaker = entity.GetComponentInChildren<PathBaker>();
                    }
                }

                _enemyPathBaker.BakeMap();
            }
        }
    }
}
