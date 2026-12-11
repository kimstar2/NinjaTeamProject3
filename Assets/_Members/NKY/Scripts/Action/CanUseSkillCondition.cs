using System;
using _Members.PJH._01.Script;
using _TevLib.ModuleSystem;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CanUseSkill", story: "can [Self] use Skill", category: "Conditions", id: "a0c55aa56939601dd6d9146573555b36")]
public partial class CanUseSkillCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    private ModuleOwner _owner;
    private SkillModule _skillModule;

    public override bool IsTrue()
    {
        if(_skillModule == null)
            return false;
        Debug.Log(_skillModule.CanUseSkill);
        Debug.Log(!_skillModule.IsUsingSkill);
        return _skillModule.CanUseSkill && !_skillModule.IsUsingSkill;
    }

    public override void OnStart()
    {
        if(Self.Value == null)
            return;
        
        if(!Self.Value.TryGetComponent(out _owner))
            return;
        
        _skillModule = _owner.GetModule<SkillModule>();
    }

    public override void OnEnd()
    {
    }
}
