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

        public void SpawnElevator()
        {
            if (_enemyList.IsCleared())
            {
                var obj = Instantiate(elevatorPrefab, _node.Room.center, Quaternion.identity);
                Elevators = obj.GetComponent<ElevatorAll>();

                onCreated?.Invoke();
            }
        }

        //private void DestroyBlock()  쓰지마세요
        //{
        //    Collider2D[] objects = Physics2D.OverlapBoxAll(Elevators.transform.position, destroyBoxSize, 0, destroyObjectLayer);

        //    foreach (var obj in objects)
        //    {
        //        Destroy(obj);
        //    }
        //}
    }
}
