using System;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.NKY.Scripts.Enemy;
using _Members.NKY.Scripts.Interface;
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

    private bool _canAttack = true;

    protected override Status OnStart()
    {
        if(!_canAttack)
            return Status.Failure;
            
        if(Self.Value == null || !Self.Value.TryGetComponent(out _owner))
            return Status.Failure;
        
        if(Target.Value == null)
            return Status.Failure;

        _weaponHandler = _owner.GetModule<AgentWeaponHandler>();
        
        if(_weaponHandler == null || _weaponHandler.CurrentWeapon == null)
            return Status.Failure;

        Attack();
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if(_canAttack)
            return Status.Success;
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (_weaponHandler?.CurrentWeapon != null)
        {
            _weaponHandler.CurrentWeapon.OnEndAttack -= EndAttack;
        
            // 무기가 아직 공격 중이라면 취소 호출 (IAsyncWeapon 인터페이스 활용)
            if (_weaponHandler.CurrentWeapon is IAsyncWeapon asyncWeapon)
            {
                asyncWeapon.CancelToken();
            }
        }

        _canAttack = true;
    }

    private void Attack()
    {
        if(_weaponHandler == null || _weaponHandler.CurrentWeapon == null)
            return;
        
        _canAttack = false;
        _weaponHandler.CurrentWeapon.OnEndAttack += EndAttack;
        _weaponHandler.Attack(new AttackData(Target.Value.transform.position,true));
    }

    private void EndAttack()
    {
        if (_weaponHandler?.CurrentWeapon != null)
            _weaponHandler.CurrentWeapon.OnEndAttack -= EndAttack;

        NextAttackTime.Value = Time.time + Cooldown.Value;
        _canAttack = true;
    }
}

