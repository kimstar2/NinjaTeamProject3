using System;
using _Members.KJY._01.Scripts.Agent.Enemy;
using _Members.KJY._01.Scripts.Agent;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "DetectAction", story: "[Enemy] Detect [TargetGO]", category: "Action/Enemy", id: "4b4beb66d963743c5fb76086c62dba2c")]
public partial class DetectAction : Action
{
    [SerializeReference] public BlackboardVariable<DetectableEnemy> Enemy;
    [SerializeReference] public BlackboardVariable<GameObject> TargetGO;

    protected override Status OnStart()
    {
        DetectableEnemy enemy = Enemy.Value;
        if (enemy == null || enemy.TargetDetector == null) return Status.Failure;
        
        enemy.TargetDetector.Detect();
        
        float bestDistance = float.MaxValue;
        GameObject bestTarget = null;
        for (int i = 0; i < enemy.TargetDetector.Count; ++i)
        {
            var agent = enemy.TargetDetector.Result[i].GetComponentInParent<AbstractAgent>();
            if (agent == null || agent == enemy || agent.IsDead) continue;
            float sqr = ((Vector2)(agent.transform.position - enemy.transform.position)).sqrMagnitude;
            if (sqr > enemy.EnemyData.detectRange * enemy.EnemyData.detectRange) continue;
            if (!(sqr < bestDistance)) continue;
            
            bestDistance = sqr;
            bestTarget = agent.gameObject;
        }
        
        TargetGO.Value = bestTarget;
        
        return bestTarget != null ? Status.Success : Status.Failure;
    }
}

