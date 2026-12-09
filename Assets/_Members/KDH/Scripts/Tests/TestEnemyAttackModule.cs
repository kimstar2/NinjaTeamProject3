using _Members.KJY._01.Scripts.Agent.Combat;
using UnityEngine;

namespace _Members.KDH.Scripts
{
    public class TestEnemyAttackModule : MonoBehaviour
    {
        DamageData damageData = new(float.MaxValue, Vector2.zero);

        private void OnCollisionEnter2D(Collision2D collision)
        {
            collision.gameObject.GetComponentInChildren<TestEnemy>().ApplyDamage(damageData);
        }
    }
}
