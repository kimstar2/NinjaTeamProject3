using _Members.CJY.Scripts.Patterns;
using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "PatternReadyCondition", story: "[Pattern] Ready?", category: "Conditions", id: "e18938957cd0a369950855e7655aec27")]
public partial class PatternReadyCondition : Condition
{
    [SerializeReference] public BlackboardVariable<BossPattern> Pattern;

    public override bool IsTrue()
    {
        return Pattern.Value != null && Pattern.Value.CanPlay();
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
