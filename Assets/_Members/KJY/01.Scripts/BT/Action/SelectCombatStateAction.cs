using System;
using _Members.KJY._01.Scripts.Agent.Enemy;
using _Members.NKY.Scripts.Enemy;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Select Combat State", story: "[Enemy] checks combat range to [TargetGO]", category: "Action/Enemy", id: "9a17c82001284313abcb92fb403a4e22")]
public partial class SelectCombatStateAction : Unity.Behavior.Action
{
    [SerializeReference] public BlackboardVariable<DetectableEnemy> Enemy;
    [SerializeReference] public BlackboardVariable<GameObject> TargetGO;

    protected override Status OnStart() => Status.Running;

    protected override Status OnUpdate()
    {
        EnemyState state = Enemy.Value.GetCombatState(TargetGO.Value);
        if (state == EnemyState.IDLE) TargetGO.Value = null;
        Enemy.Value.SendState(state);
        return Status.Success;
    }
}
