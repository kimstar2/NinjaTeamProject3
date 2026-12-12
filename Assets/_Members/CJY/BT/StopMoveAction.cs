using _Members.CJY.Scripts;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StopMoveAction", story: "[Boss] Stop", category: "Action", id: "9f6898d294c66f617ce64c13f7d4166a")]
public partial class StopMoveAction : Action
{
    [SerializeReference] public BlackboardVariable<Boss> Boss;

    protected override Status OnStart()
    {
        if (Boss.Value == null) return Status.Failure;

        Boss.Value.MoveCompo.StopMove();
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

