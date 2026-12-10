using System;
using Unity.Behavior;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Select Pattern", story: "[Self] Select Pattern", category: "Action/Boss", id: "7b2e4c91a3d84f0e9c6a5d1f8e3b2a47")]
public partial class SelectPatternAction : AbstractAction
{
    protected override Status OnStart()
    {
        if (!GetBoss()) return Status.Failure;

        boss.MoveCompo.StopMove();

        BossActionType next = boss.SelectPattern();
        if (next != BossActionType.CHASE)
            boss.ChangeAction(next);

        return Status.Success;
    }
}
