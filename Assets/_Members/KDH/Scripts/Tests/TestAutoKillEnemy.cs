using _Members.KDH.Scripts.Map;
using _Members.KJY._01.Scripts.Agent.Combat;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.KDH.Scripts
{
    public class TestAutoKillEnemy : MonoBehaviour
    {
        [SerializeField] private ElevatorGenerator elevatorGenerator;
        [SerializeField] private BSPMapGenerator mapGenerator;
        [SerializeField] private EnemyList enemyList;
        [SerializeField] private MapLoader mapLoader;

        private void Update()
        {
            if (Keyboard.current.kKey.wasPressedThisFrame)
            {
                foreach (var enemyHealth in enemyList.EnemyHealthCompos)
                {
                    enemyHealth.TakeDamage(10000);
                }
            }

            if (Keyboard.current.gKey.wasPressedThisFrame)
            {
                elevatorGenerator.GetEnemyList(enemyList);
                elevatorGenerator.GetNode(mapGenerator.GetNearestNode());
                elevatorGenerator.SpawnElevator(mapLoader.CurrentMapData.mapType);
            }
        }
    }
}
