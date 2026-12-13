using _Members.KDH.Scripts.Object;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KDH.Scripts.Map
{
    public class ElevatorGenerator : MonoBehaviour
    {
        private EnemyList _enemyList;
        private BSPNode _node;

        [SerializeField] private GameObject elevatorPrefab;
        [SerializeField] private UnityEvent onCreated;

        public ElevatorAll Elevators { get; private set; }

        public void GetNode(BSPNode node)
        {
            _node = node;
        }

        public void GetEnemyList(EnemyList enemyList)
        {
            _enemyList = enemyList;
        }

        public void SpawnElevator(MapType type)
        {
            if (type == MapType.enemyStage)
            {
                if (_enemyList.IsCleared())
                {
                    var obj = Instantiate(elevatorPrefab, _node.Room.center, Quaternion.identity);
                    Elevators = obj.GetComponent<ElevatorAll>();

                    onCreated?.Invoke();
                }
            }
            else if (type == MapType.bossStage)
            {
                var obj = Instantiate(elevatorPrefab, new Vector3(0, 10, 0), Quaternion.identity);
                Elevators = obj.GetComponent<ElevatorAll>();

                onCreated?.Invoke();
            }
        }
    }
}
