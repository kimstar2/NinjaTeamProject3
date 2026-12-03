using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts
{
    public class EnemyList : MonoBehaviour
    {
        public List<TestEnemy> Enemies { get; private set; } = new List<TestEnemy>();

        public void RemoveAllEnemy() // 이건 맵 이동되고 적들 생성 직전에 하기
        {
            Enemies.Clear();
        }

        public void AddEnemis(List<TestEnemy> enemis)
        {
            foreach (var enemy in enemis)
            {
                Enemies.Add(enemy);
            }
        }

        public void EnemyAllSubscribe(List<TestEnemy> enemis, ElevatorGenerator elevatorGenerator)
        {
            foreach (var enemy in enemis)
            {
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
