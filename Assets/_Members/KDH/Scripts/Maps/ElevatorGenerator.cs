using _Members.KDH.Scripts.Object;
using _Members.KJY._01.Scripts.Agent.Combat;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KDH.Scripts.Map
{
    public class ElevatorGenerator : MonoBehaviour
    {
        private EnemyList _enemyList;
        private BSPNode _node;

        [SerializeField] private GameObject elevatorPrefab;

        public ElevatorAll Elevators { get; private set; }

        [SerializeField] private UnityEvent onCreated;

        public void GetNode(BSPNode node)
        {
            _node = node;
        }

        public void GetEnemyList(EnemyList enemyList)
        {
            _enemyList = enemyList;
        }

        public void SpawnElevator(DamageData _)
        {
            if (_enemyList.IsCleared())
            {
                var obj = Instantiate(elevatorPrefab, _node.Room.center, Quaternion.identity);
                Elevators = obj.GetComponent<ElevatorAll>();
             
                onCreated?.Invoke();
            }
        }
    }
}
