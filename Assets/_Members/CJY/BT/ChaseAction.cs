using _Members.CJY.Scripts;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ChaseAction", story: "[Boss] Chase [Target]", category: "Action", id: "242f4297d5a39ffc586d30036b82c494")]
public partial class ChaseAction : Action
{
    [SerializeReference] public BlackboardVariable<Boss> Boss;
    [SerializeReference] public BlackboardVariable<Transform> Target;

    protected override Status OnStart()
    {
        Boss boss = Boss.Value;
        if (boss == null) return Status.Failure;

        if (Target.Value == null)
        {
            boss.MoveCompo.StopMove();
            return Status.Failure;
        }

        Vector2 dir = (Target.Value.position - boss.transform.position).normalized;
        boss.MoveCompo.Move(dir, boss.BossData.Speed);
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

