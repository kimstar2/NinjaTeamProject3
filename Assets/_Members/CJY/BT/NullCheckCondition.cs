using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "NullCheckCondition", story: "[Target] [IsNull]?", category: "Conditions", id: "fa4e191ecfe046d895d9f53df12fcc00")]
public partial class NullCheckCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Transform> Target;
    [SerializeField] public BlackboardVariable<bool> IsNull = new BlackboardVariable<bool>(true);
    

    public override bool IsTrue()
    {
        return (Target.Value == null) == IsNull.Value;
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
