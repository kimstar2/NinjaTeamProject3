using _Members.KJY._01.Scripts.Agent;
using _TevLib.HashDataSystem;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayAnim", story: "[Agent] Render [AnimHash] [isRestart]", category: "Action/Animation", id: "5a859aa49e59a011d00114e0343b40c9")]
public partial class PlayAnimAction : Action
{
    [SerializeReference] public BlackboardVariable<AbstractAgent> Agent;
    [SerializeReference] public BlackboardVariable<AnimHashSO> AnimHash;
    [SerializeReference] public BlackboardVariable<bool> IsRestart;

    protected override Status OnStart()
    {
        if (Agent.Value == null || Agent.Value.AgentRenderer == null || AnimHash.Value == null)
            return Status.Failure;
        
        if (IsRestart.Value)
            Agent.Value.AgentRenderer.RenderClip(AnimHash.Value.HashValue);
        else
            Agent.Value.AgentRenderer.RenderClipIfNotPlaying(AnimHash.Value.HashValue);
        return Status.Success;
    }
}

