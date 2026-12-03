using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "WaitAttackCooldownAction", story: "Wait Attack [NextAttackTime]", category: "Action", id: "c444fc5c460a694c8ece02778e85af42")]
public partial class WaitAttackCooldownAction : Action
{
    [SerializeReference] public BlackboardVariable<float> NextAttackTime;

    protected override Status OnUpdate()
    {
        if (Time.time >= NextAttackTime.Value)
            return Status.Success;

        return Status.Running;
    }
}

