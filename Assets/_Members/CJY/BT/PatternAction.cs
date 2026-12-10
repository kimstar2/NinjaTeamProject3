using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Pattern", story: "[Self] Play [Pattern] then [Next]", category: "Action/Boss", id: "2c9f4be07d1a4c5389e6a0b1f3d75c68")]
public partial class PatternAction : AbstractAction
{
    [SerializeReference] public BlackboardVariable<BossActionType> Pattern = new(BossActionType.ATTACK);
    [SerializeReference] public BlackboardVariable<BossActionType> Next = new(BossActionType.CHASE);

    protected override Status OnStart()
    {
        if (!GetBoss()) return Status.Failure;

        boss.PlayPattern(Pattern.Value);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (boss.IsPatternPlaying) return Status.Running;
        
        if (Pattern.Value == BossActionType.DEAD) return Status.Running;

        boss.ChangeAction(Next.Value);
        return Status.Success;
    }

    protected override void OnEnd()
    {
        if (boss != null) boss.StopPattern();
    }
}
