using _Members.KJY._01.Scripts.Agent.Combat;
using UnityEngine;

namespace _Members.KDH.Scripts
{
    public class ElevatorGenerator : MonoBehaviour
    {
        // 프리팹 하나에 골드엘베, 경험치엘베, 보스엘베 이렇게 한번에 가지고 있는 프리팹으로 쓸 예정
        [SerializeField] private GameObject elevatorPrefab;

        private EnemyList _enemyList;
        private BSPNode _node;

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
                Instantiate(elevatorPrefab, _node.Room.center, Quaternion.identity);
        }
    }
}
