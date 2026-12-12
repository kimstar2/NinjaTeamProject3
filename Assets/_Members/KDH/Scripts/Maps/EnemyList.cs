using _Members.KJY._01.Scripts.Agent.Combat;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class EnemyList : MonoBehaviour
    {
        [field: SerializeField] public List<HealthCompo> EnemyHealthCompos { get; private set; } = new List<HealthCompo>();

        public void AddEnemis(IReadOnlyList<BehaviorGraphAgent> enemis)
        {
            EnemyHealthCompos.Clear();

            foreach (var enemy in enemis)
            {
                EnemyHealthCompos.Add(enemy.GetComponentInChildren<HealthCompo>());
            }
        }

        public void EnemyAllSubscribe(ElevatorGenerator elevatorGenerator, BSPMapGenerator mapGenerators)
        {
            foreach (var enemy in EnemyHealthCompos)
            {
                enemy.OnDead += () => elevatorGenerator.GetNode(mapGenerators.GetNearestNode());
                enemy.OnDead += elevatorGenerator.SpawnElevator;
            }
        }

        public bool IsCleared() // 적 죽을 때 마다 클리어 된 건지 채크하기
        {
            foreach (var enemy in EnemyHealthCompos)
            {
                if (!enemy.IsDead)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
