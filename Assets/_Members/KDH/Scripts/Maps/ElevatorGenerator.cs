using _Members.KDH.Scripts.Object;
using System.Collections.Generic;
using System.Linq;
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

        public ElevatorAll ElevatorAll { get; private set; }
        public List<Elevator> Elevators { get; private set; } = new List<Elevator>();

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
            Elevators.Clear();

            if (type == MapType.enemyStage)
            {
                if (_enemyList.IsCleared())
                {
                    var obj = Instantiate(elevatorPrefab, _node.Room.center, Quaternion.identity);
                    ElevatorAll = obj.GetComponent<ElevatorAll>();
                    var elevators = obj.GetComponentsInChildren<Elevator>();
                    Elevators = elevators.ToList();

                    onCreated?.Invoke();
                }
            }
            else if (type == MapType.bossStage)
            {
                var obj = Instantiate(elevatorPrefab, new Vector3(0, 10, 0), Quaternion.identity);
                ElevatorAll = obj.GetComponent<ElevatorAll>();
                var elevators = obj.GetComponentsInChildren<Elevator>();
                Elevators = elevators.ToList();

                onCreated?.Invoke();
            }
        }
    }
}
