using _Members.KDH.Scripts.Map;
using _Members.KJY._01.Scripts.Agent.Combat;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.KDH.Scripts
{
    public class TestAutoKillEnemy : MonoBehaviour
    {
        private List<HealthCompo> _healCompos = new List<HealthCompo>();

        [SerializeField] private EnemyList enemyList;

        private void Awake()
        {
            _healCompos = enemyList.EnemyHealthCompos;
        }

        private void Update()
        {
            if (Keyboard.current.kKey.wasPressedThisFrame)
            {
                foreach (var enemyHealth in _healCompos)
                {
                    enemyHealth.TakeDamage(10000);
                }
            }
        }
    }
}
