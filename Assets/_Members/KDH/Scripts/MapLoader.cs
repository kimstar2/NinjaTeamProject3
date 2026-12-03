using UnityEngine;

namespace _Members.KDH.Scripts
{
    public class MapLoader : MonoBehaviour
    {
        [Header("Components")]
        [field: SerializeField] public BSPMapGenerator MapGenerator { get; private set; }
        [field: SerializeField] public TilemapGenerator TilemapGenerator { get; private set; }
        [field: SerializeField] public MapColliderGenerator ColliderGenerator { get; private set; }
        [field: SerializeField] public MapSpawnPointer SpawnPointer { get; private set; }
        [field: SerializeField] public EnemyGenerator EnemyGenerator { get; private set; }
        [field: SerializeField] public ElevatorGenerator ElevatorGenerator { get; private set; }
        [field: SerializeField] public EnemyList EnemyList { get; private set; }

        private void Start()
        {
            MapGenerate();

            EnemyGenerator.OnEnemySpawned += EnemyList.AddEnemis;
            ElevatorGenerator.GetNode(MapGenerator.RootNode); // 내 위치 근처에서 가장 가까운 방에 설치하기 위해 노드를 찾아서 넣어주기(아직 이건 구현X)
            foreach (var enemy in EnemyList.Enemies)
            {
                enemy.OnDead += ElevatorGenerator.SpawnElevator;
            }
        }

        private void MapGenerate()
        {
            MapGenerator.GenerateMap();
            TilemapGenerator.GenerateTiles(MapGenerator);
            ColliderGenerator.SetCollider();
            SpawnPointer.PlayerSpawn(MapGenerator);
            EnemyGenerator.SpawnEnemies(MapGenerator);
        }

        public void MapLoad() // SO로 맵 정보 끌어오기
        {
            if (EnemyList.IsCleared())
            {

            }
        }
    }
}
