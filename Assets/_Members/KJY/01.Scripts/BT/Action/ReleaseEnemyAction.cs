using System;
using _Members.KJY._01.Scripts.Agent.Enemy;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Release Enemy", story: "Release [Enemy] after death", category: "Action/Enemy", id: "a1ee8ba33e9a4170ab1536597bd38e62")]
public partial class ReleaseEnemyAction : Unity.Behavior.Action
{
    [SerializeReference] public BlackboardVariable<DetectableEnemy> Enemy;

    protected override Status OnStart()
    {
        Enemy.Value.RequestRelease();
        return Status.Success;
    }
}
