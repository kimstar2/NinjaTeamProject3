using System;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _TevLib.ModuleSystem;
using DG.Tweening;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AttackEnemy", story: "[Self] Attack [Target] on [Cooldown] out [NextAttackTime]", category: "Action", id: "36cf77f991545ae3aee916ec715bd2f6")]
public partial class AttackEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Cooldown;
    [SerializeReference] public BlackboardVariable<float> NextAttackTime;
    
    private ModuleOwner _owner;
    private AgentWeaponHandler _weaponHandler;

    private bool _isEnd;

    protected override Status OnStart()
    {
        if(Self.Value == null || !Self.Value.TryGetComponent(out _owner))
            return Status.Failure;
        
        if(Target.Value == null)
            return Status.Failure;

        _weaponHandler = _owner.GetModule<AgentWeaponHandler>();
        
        if(_weaponHandler == null)
            return Status.Failure;
        
        _weaponHandler.OnAttackSuccess += EndAttack;
        
        _weaponHandler.Attack(new AttackData(Target.Value.transform.position,true));
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(_isEnd)
            return Status.Success;
        return Status.Running;
    }

    protected override void OnEnd()
    {
        _isEnd = false;
        _weaponHandler.OnAttackSuccess -= EndAttack;
    }

    private void EndAttack()
    {
        NextAttackTime.Value = Time.time + Cooldown.Value;
        _isEnd = true;
    }
}

