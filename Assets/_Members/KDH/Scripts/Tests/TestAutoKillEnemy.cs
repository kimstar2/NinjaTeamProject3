using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.KDH.Scripts
{
    public class TestAutoKillEnemy : MonoBehaviour
    {
        private void Update()
        {
            if (Keyboard.current.kKey.wasPressedThisFrame)
            {
                TestEnemy[] enemies = FindObjectsByType<TestEnemy>(FindObjectsSortMode.None);
                foreach (var enemy in enemies)
                {
                    enemy.ApplyDamage(new KJY._01.Scripts.Agent.Combat.DamageData(101, Vector2.zero));
                }
            }
        }
    }
}
