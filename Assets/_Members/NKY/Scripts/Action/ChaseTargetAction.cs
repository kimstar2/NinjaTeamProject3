using System;
using System.Threading;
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

        private AbstractEnemy _agent;

        private CancellationTokenSource _cts;

        private bool _isCompleted;
        private bool _isSuccess;

        protected override Status OnStart()
        {
            _agent = Self?.Value?.GetComponent<AbstractEnemy>();

            GameObject target = Target?.Value;
            
            if (target == null || _agent == null)
                return Status.Failure;

            if (_cts != null && !_cts.IsCancellationRequested)
            {
                return Status.Running;
            }

            _cts = new CancellationTokenSource();

            _isCompleted = false;
            _isSuccess = false;

            ChaseAsync(target, _cts.Token).Forget();

            return Status.Running;
        }

        private async UniTaskVoid ChaseAsync(
            GameObject target,
            CancellationToken token)
        {
            try
            {
                Debug.Log($"[{Time.frameCount}] 추적 시작");
                await _agent.MoveCompo.StartTargetMove(target, token);
                _isSuccess = true; // 빠져 있던 줄
                float dist = Vector2.Distance(_agent.transform.position, target.transform.position);
                Debug.Log($"[{Time.frameCount}] 이동 종료, 남은 거리 {dist}");
            }
            catch (OperationCanceledException)
            {
                _isSuccess = false;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                _isSuccess = false;
                throw;
            }
            finally
            {
                if (_cts != null && _cts.Token == token)
                    _isCompleted = true;
            }
        }

        protected override Status OnUpdate()
        {
            if (!_isCompleted)
                return Status.Running;

            return _isSuccess ? Status.Success : Status.Failure;
        }

        protected override void OnEnd()
        {
            _cts?.Cancel();
            _agent.MoveCompo.StopAstarMove();
            _cts?.Dispose();
            _cts = null;
        }
    }
}

