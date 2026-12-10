using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.NKY.Scripts.Enemy;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent
{
    public class TestAgent : AbstractAgent
    {
        [SerializeField] private EliteEnemyElemental elemental;

        protected override void HandleDead()
        {
        }
    }
}