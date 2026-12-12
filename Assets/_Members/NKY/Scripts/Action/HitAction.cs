using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.NKY.Scripts;
using _TevLib.FeedbackSystem;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Hit", story: "[Self] Hit", category: "Action", id: "ad1c2a9459444ad34b020e84ba6d301f")]
public partial class HitAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    
    FeedbackPlayer _feedback;

    protected override Status OnStart()
    {
        if(Self.Value == null)
            return Status.Failure;
        
        _feedback = Self.Value.GetComponentInChildren<FeedbackPlayer>();
        
        if(_feedback  == null)
            return Status.Failure;
        
        _feedback.PlayAllFeedback();
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return _feedback.IsPlaying ? Status.Running : Status.Success;
    }

    protected override void OnEnd()
    {
        if (_feedback != null)
            _feedback.StopAllFeedback();
    }
}

