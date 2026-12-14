using System;
using System.Collections.Generic;
using System.Linq;
using _Members.NKY.Scripts.Enemy.Ghost;
using _Members.CJY.Scripts;
using _Members.JJW._01.Code;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

[RequireComponent(typeof(CircleOverlap))]
public class DetectEnemy : MonoBehaviour
{
    [SerializeField] private CircleOverlap hitArea;

    public Collider2D[] Hits { get; private set; } = Array.Empty<Collider2D>();
    public Transform[] Targets { get; private set; } = Array.Empty<Transform>();
    internal MissileTarget[] Selected { get; private set; } = Array.Empty<MissileTarget>();

    public void OnDetectEnemy()
    {
        Vector2 center = hitArea.TargetTransform.position;
        hitArea.Detect();
        if (hitArea.Count == 0)
        {
            Hits = Array.Empty<Collider2D>();
            Selected = Array.Empty<MissileTarget>();
            Targets = Array.Empty<Transform>();
            return;
        }

        if (hitArea.Count == hitArea.Result.Length)
        {
            var allHits = new List<Collider2D>(hitArea.Count * 2);
            Physics2D.OverlapCircle(center, hitArea.Radius, hitArea.ContactFilter, allHits);
            Hits = allHits.ToArray();
        }
        else
        {
            Hits = new Collider2D[hitArea.Count];
            Array.Copy(hitArea.Result, Hits, hitArea.Count);
        }

        var caster = GetComponentInParent<AbstractAgent>();
        var enemies = new Dictionary<Transform, MissileTarget>();
        foreach (var hit in Hits)
        {
            var agent = hit.GetComponentInParent<AbstractAgent>();
            if (agent != null)
            {
                if (agent != caster && agent is not Ghost && !enemies.ContainsKey(agent.transform))
                    enemies.Add(agent.transform, new MissileTarget(agent));

                continue;
            }

            var boss = hit.GetComponentInParent<BossHealth>();
            if (boss != null && !enemies.ContainsKey(boss.transform))
                enemies.Add(boss.transform, new MissileTarget(boss, hit));
        }

        Selected = enemies.Values
            .Where(target => target.IsAlive)
            .OrderBy(target => (target.Center - center).sqrMagnitude)
            .Take(10)
            .ToArray();
        Targets = Array.ConvertAll(Selected, target => target.Root);
    }
}
