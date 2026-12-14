using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent;
using _Members.NKY.Scripts.Interface;
using _TevLib.ModuleSystem;
using _TevLib.TileAstar;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.NKY.Scripts
{
    public class AstarMovementModule : MonoModule, IAstarMoveable, IVelocityAddable
    {
        [SerializeField] private float acceleration = 40f;
        [field: SerializeField] public float MoveSpeed { get; private set; }
        [SerializeField] private LayerMask obstacleMask;
        [SerializeField] private float forcedRepathInterval = 1f;

        public Rigidbody2D RbCompo { get; private set; }
        public Vector2 MoveDir { get; private set; }
        public PathAgent PathCompo { get; private set; }
        public Vector2 AddVelocity { get; private set; }

        private float _multi = 1f;
        private Vector2 _rushVelocity;
        private float _rushAcceleration;
        public bool IsRushing { get; private set; }

        public void BeginRush(float rushAcceleration)
        {
            IsRushing = true;
            _rushAcceleration = rushAcceleration;
            RbCompo.linearVelocity = Vector2.zero;
        }

        public void SetRushVelocity(Vector2 velocity) => _rushVelocity = velocity;

        public void EndRush()
        {
            if (!IsRushing) return;
            IsRushing = false;
            _rushVelocity = Vector2.zero;
            if (RbCompo != null) RbCompo.linearVelocity = Vector2.zero;
        }
        private CancellationTokenSource _followCts;
        private int _requestId;

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            RbCompo = owner.GetComponent<Rigidbody2D>();
            PathCompo = owner.GetComponent<PathAgent>();

            if (PathCompo == null)
                Debug.LogError("Path composer not found");

            if (RbCompo == null)
                Debug.LogError("Rb composer not found");
        }

        private void FixedUpdate()
        {
            RbCompo.linearVelocity = Vector2.MoveTowards(RbCompo.linearVelocity,
                IsRushing ? _rushVelocity : MoveDir * (MoveSpeed * _multi) + AddVelocity,
                (IsRushing ? _rushAcceleration : acceleration) * Time.fixedDeltaTime);
        }

        public async UniTask StartTargetMove(GameObject target, CancellationToken token)
        {
            if (target == null)
                return;

            target.TryGetComponent(out Collider2D targetBody);
            Vector3Int lastCell = new Vector3Int(int.MinValue, 0, 0);
            float nextRepath = 0f;
            
            await UniTask.Delay(Random.Range(0, 100), cancellationToken: token);
            
            while (target != null)
            {
                token.ThrowIfCancellationRequested();

                Vector2 targetPos = targetBody != null
                    ? targetBody.bounds.center
                    : target.transform.position;
                Vector3Int cell = PathAgent.WorldToCell(targetPos);

                // 타겟 셀이 바뀌었거나 일정 시간이 지났을 때만 재탐색
                if (cell != lastCell || Time.time >= nextRepath)
                {
                    lastCell = cell;
                    nextRepath = Time.time + forcedRepathInterval;
                    StartAstarMove(targetPos, token).Forget();
                }

                await UniTask.Delay(100, cancellationToken: token);
            }
        }

        public async UniTask<bool> StartAstarMove(Vector2 destination, CancellationToken token)
        {
            int requestId = ++_requestId;
            List<Vector2> path = new List<Vector2>();

            int count = await PathCompo.GetPath(
                PathAgent.WorldToCell(PathCompo.Center),
                PathAgent.WorldToCell(destination),
                path, obstacleMask);

            if (count <= 0 || requestId != _requestId || token.IsCancellationRequested)
                return false;

            // 새 경로가 준비된 뒤에 이전 이동 끄기
            _followCts?.Cancel();
            _followCts?.Dispose();
            _followCts = CancellationTokenSource.CreateLinkedTokenSource(token);
            CancellationToken followToken = _followCts.Token;

            foreach (Vector2 point in path)
            {
                while ((point - RbCompo.position).sqrMagnitude > 0.01f)
                {
                    SetDirection((point - RbCompo.position).normalized);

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
            return true;
        }

        public void StopAstarMove()
        {
            _requestId++;
            _followCts?.Cancel();
            PathCompo.CancelPath();
            SetDirection(Vector2.zero);
        }

        public void SetDirection(Vector2 moveDir) => MoveDir = moveDir;
        public void SetMulti(float multi) => _multi = multi;
        public void SetSpeed(float speed) => MoveSpeed = speed;
        public void SetAddVelocity(Vector2 velocity) => AddVelocity = velocity;
    }
}