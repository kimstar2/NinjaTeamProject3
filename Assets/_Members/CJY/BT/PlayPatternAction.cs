using _Members.CJY.Scripts;
using _Members.CJY.Scripts.Patterns;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayPatternAction", story: "[Boss] Play [Pattern]", category: "Action", id: "69f02d8e7fd27699f4ffbae1a01db5b7")]
public partial class PlayPatternAction : Action
{
    [SerializeReference] public BlackboardVariable<Boss> Boss;
    [SerializeReference] public BlackboardVariable<BossPattern> Pattern;

    protected override Status OnStart()
    {
        if (Boss.Value == null || Pattern.Value == null) return Status.Failure;

        Boss.Value.PlayPattern(Pattern.Value);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Boss.Value.IsPatternPlaying ? Status.Running : Status.Success;
    }

    protected override void OnEnd()
    {
        if (Boss.Value != null && Boss.Value.IsPatternPlaying)
        {
            Boss.Value.StopPattern();
        }
    }
}

