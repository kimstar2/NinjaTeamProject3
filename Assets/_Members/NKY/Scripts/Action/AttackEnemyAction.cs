using System;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Agent.Enemy;
using _Members.NKY.Scripts.Enemy;
=======
>>>>>>> parent of 7f4332f (Enemy and Feedback)
using _TevLib.ModuleSystem;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "AttackEnemy", story: "[Self] Attack [Target] on [Cooldown] out [NextAttackTime]", category: "Action", id: "36cf77f991545ae3aee916ec715bd2f6")]
public partial class AttackEnemyAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Cooldown;
    [SerializeReference] public BlackboardVariable<float> NextAttackTime;

    private AgentWeaponHandler _handler;
    private DetectableEnemy _basicEnemy;
    private AbstractWeapon _attackingWeapon;
    private bool _finished;

    protected override Status OnStart()
    {
        if (Self?.Value == null || !Self.Value.TryGetComponent(out ModuleOwner owner))
            return Status.Failure;

        _handler = owner.GetModule<AgentWeaponHandler>();
        _basicEnemy = owner as DetectableEnemy;
        _finished = false;
        return OnUpdate();
    }

    protected override Status OnUpdate()
    {
        if (_finished) return Status.Success;
        if (_attackingWeapon != null) return Status.Running;

        GameObject target = Target?.Value;
        if (_basicEnemy != null && _basicEnemy.GetCombatState(target) != EnemyState.ATTACK)
            return Status.Success;
        if (target == null || _handler == null || _handler.CurrentWeapon == null)
            return Status.Failure;
        if (Time.time < NextAttackTime.Value || _handler.CurrentWeapon.IsAttacking)
            return Status.Running;

        Vector2 direction = target.transform.position - _handler.transform.position;
        _handler.SetZAngle(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        _attackingWeapon = _handler.CurrentWeapon;
        _attackingWeapon.OnEndAttack += FinishAttack;
        NextAttackTime.Value = Time.time + Cooldown.Value;
        _handler.Attack(new AttackData(target.transform.position, true));
        return _finished ? Status.Success : Status.Running;
    }

    private void FinishAttack()
    {
        NextAttackTime.Value = Time.time + Cooldown.Value;
        _finished = true;
    }

    protected override void OnEnd()
    {
        if (_attackingWeapon != null)
            _attackingWeapon.OnEndAttack -= FinishAttack;
        _attackingWeapon = null;
<<<<<<< HEAD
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
=======
>>>>>>> parent of 7f4332f (Enemy and Feedback)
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
=======
>>>>>>> parent of 450798d (save)
    }
}
