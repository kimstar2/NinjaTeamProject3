using System;
using System.Threading;
using _Members.KJY._01.Scripts.Agent.Enemy;
using _Members.NKY.Scripts.Enemy;
using Cysharp.Threading.Tasks;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

namespace _Members.NKY.Scripts.Action
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Chase Target", story: "[Self] Chase to [Target]", category: "Action", id: "5204fa02fc73e3d0506b078ac2547c14")]
    public partial class ChaseTargetAction : Unity.Behavior.Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<GameObject> Target;

        private AbstractEnemy _enemy;
        private CancellationTokenSource _movement;

        protected override Status OnStart()
        {
            if (Self?.Value == null || !Self.Value.TryGetComponent(out _enemy) || _enemy.MoveCompo == null)
                return Status.Failure;

            if (!ShouldChase()) return Status.Success;
            _movement = new CancellationTokenSource();
            _enemy.MoveCompo.StartTargetMove(Target.Value, _movement.Token).Forget();
            return Status.Running;
        }

        private bool ShouldChase()
        {
            GameObject target = Target?.Value;
            return target != null && target.activeInHierarchy && !_enemy.IsDead &&
                   (!(_enemy is DetectableEnemy basic) || basic.GetCombatState(target) == EnemyState.CHASE);
        }

        protected override Status OnUpdate() => ShouldChase() ? Status.Running : Status.Success;

        protected override void OnEnd()
        {
            _movement?.Cancel();
            _movement?.Dispose();
            _movement = null;
            if (_enemy != null) _enemy.MoveCompo?.StopAstarMove();
        }
    }
}