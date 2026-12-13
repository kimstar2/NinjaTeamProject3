using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Player;
using _Members.NKY.Scripts.Enemy;
using Cysharp.Threading.Tasks;
using Unity.Behavior;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class BossEnemySpawner : MonoBehaviour
    {
        private MapLoader _mapLoader;
        [SerializeField] private float waveDelay;
        [SerializeField] private float spawnDelay;
        [SerializeField] private int enemyCount;
        [SerializeField] private Transform[] spawner;
        [SerializeField] private EnemyDataListSo so;

        public bool CanSpawn { get; set; }

        private void Start()
        {
            _mapLoader = transform.root.GetComponentInChildren<MapLoader>();
            CanSpawn = true;
            StartEnemyWave().Forget();
        }

        private async UniTaskVoid StartEnemyWave()
        {
            while (CanSpawn)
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
            while (CanSpawn)
            {
                for (int i = 0; i < enemyCount; i++)
                {
                    await UniTask.WaitForSeconds(spawnDelay);

                    for (int j = 0; j < spawner.Length; j++)
                    {
                        if (!CanSpawn) return;

                        var entity = Instantiate(_mapLoader.CurrentMapData.mapEnemyData.GetRandomEnemy(), spawner[i].position, Quaternion.identity);
                        _mapLoader.EnemyList.EnemyHealthCompos.Add(entity.GetComponentInChildren<HealthCompo>());
                        var testEnemy = entity.GetComponent<AbstractEnemy>();
                        testEnemy.SetEnemy(GetRandomEnemyData());
                        entity.GetComponent<BehaviorGraphAgent>().BlackboardReference.GetVariable("TargetGo", out BlackboardVariable<GameObject> targetGO);
                        targetGO.Value = FindFirstObjectByType<PlayerController>().gameObject;
                    }
                }
            }
        }
        private EnemyDataSo GetRandomEnemyData()
        {
            int index = UnityEngine.Random.Range(0, so.dataList.Count);
            return so.dataList[index];
        }
    }
}
