using System;
using System.Threading;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Utils;
using _Members.PJH._01.Script;
using _TevLib.ModuleSystem;
using Cysharp.Threading.Tasks;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "UseSkill", story: "[Self] Use Skill", category: "Action", id: "513c959f8ba0a4b52a2bbf2baf7ebe97")]
public partial class UseSkillAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    private ModuleOwner _owner;
    private SkillModule _skillModule;

    private bool isCompleted;

    private CancellationTokenSource _cts;

    protected override Status OnStart()
    {
        if(Self.Value == null)
            return Status.Failure;
        
        if(!Self.Value.TryGetComponent(out _owner))
            return Status.Failure;
        
        _skillModule = _owner.GetModule<SkillModule>();
        
        if(_skillModule == null)
            return Status.Failure;

        Skill().Forget();
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(isCompleted)
            return Status.Success;
        
        return Status.Running;
    }

    protected override void OnEnd()
    {
        isCompleted = false;
    }

    private async UniTask Skill()
    {
        _cts?.KillToken();
        _cts = new CancellationTokenSource();
        
        await _skillModule.SkillAsync(_cts.Token);
        isCompleted = true;
    }
}

