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
        
        public bool CanMoveStraightOnMainThread(Vector2 start, Vector2 end)
        {
            Vector2 dir = end - start;
            float distance = dir.magnitude;
            if (distance <= 0.001f) return true;

            // 장애물 레이어에 걸리는 것이 없으면 true
            RaycastHit2D hit = Physics2D.Raycast(start, dir.normalized, distance, obstacleMask);
            return hit.collider == null;
        }

        public async UniTask StartTargetMove(GameObject target, CancellationToken token)
        {
            while (token.IsCancellationRequested == false && target != null)
            {
                token.ThrowIfCancellationRequested();
                StartAstarMove(target.transform.position, token).Forget();
                await UniTask.Delay(100, cancellationToken: token);
                
            }
        }

        public async UniTask<bool> StartAstarMove(Vector2 destination, CancellationToken token)
        {
            List<Vector2> currentPath = new List<Vector2>();
            Vector3 startPos = RbCompo.position;
            Vector3 endPos = destination;
            Vector3Int startCellPos = PathAgent.WorldToCell(startPos);
            Vector3Int destinationCellPos = PathAgent.WorldToCell(endPos);
            if (!CanMoveStraightOnMainThread(startPos, endPos))
            {
                int cornerCount = await PathCompo.GetPath(
                    startCellPos,
                    destinationCellPos,
                    currentPath,
                    obstacleMask
                );
                
                if(cornerCount <= 0)
                    return false;
            }
            else
            {
                currentPath.Add(destination);
            }

            followToDest = true;
            foreach (Vector2 point in currentPath)
            {
                currentPoint = point;
                Vector2 direction = currentPoint - RbCompo.position;
                SetDirection(direction.normalized);
                await UniTask.WaitUntil(() => Vector2.Distance(currentPoint, RbCompo.position) <= 0.1f,
                    cancellationToken: token);
                StopAstarMove();
                RbCompo.position = point;
            }
            return true;
        }

        public void StopAstarMove()
        {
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
            Debug.Log("1");
            MoveSpeed = speed;
        }
        public void SetAddVelocity(Vector2 velocity)
        {
            AddVelocity = velocity;
        }
    }
}
