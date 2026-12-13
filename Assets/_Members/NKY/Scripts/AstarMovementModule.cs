using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using _Members.KJY._01.Scripts.Agent;
using _Members.NKY.Scripts.Interface;
using _TevLib.ModuleSystem;
using _TevLib.TileAstar;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;

namespace _Members.NKY.Scripts
{
    public class AstarMovementModule : MonoModule, IAstarMoveable, IVelocityAddable
    { 
        [SerializeField] private float acceleration = 40f;
        [field:SerializeField] public float MoveSpeed { get; private set; }
        [SerializeField] private LayerMask obstacleMask;
        public Rigidbody2D RbCompo { get; private set; }
        public Vector2 MoveDir { get; private set; }
        public PathAgent PathCompo { get; private set; }
        public Vector2 AddVelocity { get; private set; }
        private Vector2 currentPoint;
        private bool followToDest;
        private Vector3 nextDir;
        private float _multi = 1f;
        
        private CancellationTokenSource _followCts;
        private int _requestId;
        

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            RbCompo = owner.GetComponent<Rigidbody2D>();
            PathCompo = owner.GetComponent<PathAgent>();

            if (PathCompo == null)
            {
                Debug.LogError("Path composer not found");
            }

            if (RbCompo == null)
            {
                Debug.LogError("Rb composer not found");
            }
        }

        private void FixedUpdate()
        {
            RbCompo.linearVelocity = Vector2.MoveTowards(RbCompo.linearVelocity, MoveDir * (MoveSpeed * _multi) + AddVelocity,
                acceleration * Time.fixedDeltaTime);
        }

        public async UniTask StartTargetMove(GameObject target, CancellationToken token)
        {
            while (token.IsCancellationRequested == false && target != null)
            {
                token.ThrowIfCancellationRequested();
                Vector2 targetPos = target.TryGetComponent(out Collider2D col)
                    ? (Vector2)col.bounds.center
                    : (Vector2)target.transform.position;
                StartAstarMove(targetPos, token).Forget();
                await UniTask.Delay(100, cancellationToken: token);
            }
        }

        public async UniTask<bool> StartAstarMove(Vector2 destination, CancellationToken token)
        {
            int requestId = ++_requestId;
            List<Vector2> path = new List<Vector2>();

            Vector2 destCenter = destination;
            int count = await PathCompo.GetPath(
                PathAgent.WorldToCell(PathCompo.Center),
                PathAgent.WorldToCell(destCenter),
                path, obstacleMask);
            Debug.Log($"count={count}, pos={RbCompo.position}, " +
                      $"first={(count > 0 ? path[0] : Vector2.zero)}, speed={MoveSpeed * _multi}");

            if (count <= 0 || requestId != _requestId || token.IsCancellationRequested)
                return false;

            // 새 경로가 준비된 뒤에 이전 이동 끄기
            _followCts?.Cancel();
            _followCts?.Dispose();
            _followCts = CancellationTokenSource.CreateLinkedTokenSource(token);
            CancellationToken followToken = _followCts.Token;
            
            int start = 0;
            if (path.Count > 1 &&
                Vector2.Dot(RbCompo.position - path[0], path[1] - path[0]) > 0f)
                start = 1;

            followToDest = true;
            for (int i = start; i < path.Count; i++)
            {
                Vector2 point = path[i];
                while (Vector2.Distance(point, RbCompo.position) > 0.1f)
                {
                    SetDirection((point - RbCompo.position).normalized); // 매번 방향 갱신
                    bool canceled = await UniTask.Yield(PlayerLoopTiming.FixedUpdate, followToken)
                        .SuppressCancellationThrow();
                    if (canceled)
                    {
                        if (token.IsCancellationRequested) StopAstarMove();
                        return false;
                    }
                }
            }

            SetDirection(Vector2.zero);
            followToDest = false;
            return true;
        }

        public void StopAstarMove()
        {
            _requestId++;
            _followCts?.Cancel();
            PathCompo.CancelPath();
            SetDirection(Vector2.zero);
            followToDest = false;
        }
        
        public void SetDirection(Vector2 moveDir)
        {
            MoveDir = moveDir;
        }

        public void SetMulti(float multi)
        {
            _multi = multi;
        }

        public void SetSpeed(float speed)
        {
            MoveSpeed = speed;
        }
        public void SetAddVelocity(Vector2 velocity)
        {
            AddVelocity = velocity;
        }
    }
}
