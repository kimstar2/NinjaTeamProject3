using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts.Map
{
    public class EnemyList : MonoBehaviour
    {
        public List<TestEnemy> Enemies { get; private set; } = new List<TestEnemy>();

        public void AddEnemis(List<TestEnemy> enemis)
        {
            Enemies.Clear();

            foreach (var enemy in enemis)
            {
                Enemies.Add(enemy);
            }
        }

        public void EnemyAllSubscribe(ElevatorGenerator elevatorGenerator, BSPMapGenerator mapGenerators)
        {
            foreach (var enemy in Enemies)
            {
                enemy.OnDead += (_) => elevatorGenerator.GetNode(mapGenerators.GetNearestNode());
                enemy.OnDead += elevatorGenerator.SpawnElevator;
            }
        }

        public bool IsCleared() // 적 죽을 때 마다 클리어 된 건지 채크하기
        {
            foreach (var enemy in Enemies)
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
