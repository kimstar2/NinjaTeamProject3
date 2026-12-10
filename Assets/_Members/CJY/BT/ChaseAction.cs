using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Chase", story: "[Self] Chase [Target]", category: "Action/Boss", id: "d828123e35f796d5b791ea85457b527e")]
public partial class ChaseAction : AbstractAction
{
    [SerializeReference] public BlackboardVariable<Transform> Target;

    protected override Status OnStart()
    {
        if (!GetBoss()) return Status.Failure;

        if (Target == null || Target.Value == null)
        {
            boss.MoveCompo.StopMove();
            return Status.Failure;
        }

        Vector2 dir = Target.Value.position - boss.transform.position;
        boss.MoveCompo.Move(dir.normalized, boss.BossData.Speed);
        return Status.Success;
    }
}
