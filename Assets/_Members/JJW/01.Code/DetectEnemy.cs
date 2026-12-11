using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using _Members.KJY._01.Scripts.Agent;
using _Members.CJY.Scripts;

public class DetectEnemy : MonoBehaviour
{
    [SerializeField] private float radius = 15f;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private LayerMask bossMask;

    public Collider2D[] Hits {get; private set;}
    public Transform[] Targets { get; private set; } = System.Array.Empty<Transform>();

    public void OnDetectEnemy()
    {
        Vector2 center = transform.position;
        int targetMask = enemyMask.value | bossMask.value;
        Hits = Physics2D.OverlapCircleAll(transform.position, radius, targetMask);

        var enemies = new HashSet<Transform>();


        foreach (var hit in Hits)
        {
            var agent = hit.GetComponentInParent<AbstractAgent>();
            if (agent != null)
            {
                if (!agent.IsDead)
                    enemies.Add(agent.transform);

                continue;
            }

            var boss = hit.GetComponentInParent<BossHealth>();
            if (boss != null && !boss.IsDead)
                enemies.Add(boss.transform);
        }
        Targets = enemies
            .OrderBy(enemy => ((Vector2)enemy.position - center).sqrMagnitude)
            .Take(10)
            .ToArray();

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
