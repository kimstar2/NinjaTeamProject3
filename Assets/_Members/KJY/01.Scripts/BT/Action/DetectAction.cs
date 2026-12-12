using System;
using _Members.KJY._01.Scripts.Agent.Enemy;
using _Members.NKY.Scripts.Enemy;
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

        
        if (enemy.TargetDetector.Count == 0) return Status.Failure;
        
        float bestDistance = float.MaxValue;
        GameObject bestTarget = null;
        for (int i = 0; i < enemy.TargetDetector.Count; ++i)
        {
            float sqr = (enemy.TargetDetector.Result[i].transform.position - enemy.transform.position).sqrMagnitude;
            if (!(sqr < bestDistance)) continue;
            
            bestDistance = sqr;
            bestTarget = enemy.TargetDetector.Result[i].gameObject;
        }
        
        TargetGO.Value = bestTarget;
        
        return Status.Success;
    }
}

