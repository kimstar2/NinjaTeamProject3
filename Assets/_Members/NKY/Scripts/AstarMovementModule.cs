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

<<<<<<< HEAD
<<<<<<< HEAD
=======
            // Àå¾Ö¹° ·¹ÀÌ¾î¿¡ °É¸®´Â °ÍÀÌ ¾øÀ¸¸é true
>>>>>>> parent of 7f4332f (Enemy and Feedback)
=======
            // ìž¥ì• ë¬¼ ë ˆì´ì–´ì— ê±¸ë¦¬ëŠ” ê²ƒì´ ì—†ìœ¼ë©´ true
>>>>>>> parent of 450798d (save)
            RaycastHit2D hit = Physics2D.Raycast(start, dir.normalized, distance, obstacleMask);
            return hit.collider == null;
        }

        public async UniTask StartTargetMove(GameObject target, CancellationToken token)
        {
            var path = new List<Vector2>();
            while (target != null && target.activeInHierarchy && !token.IsCancellationRequested)
            {
                await FindPath(target.transform.position, path);
                token.ThrowIfCancellationRequested();

                float refreshAt = Time.time + 0.15f;
                int corner = 0;
                do
                {
                    while (corner < path.Count && Vector2.Distance(RbCompo.position, path[corner]) <= 0.1f)
                        corner++;
                    SetDirection(corner < path.Count ? (path[corner] - RbCompo.position).normalized : Vector2.zero);
                    await UniTask.Yield(PlayerLoopTiming.FixedUpdate, token);
                } while (Time.time < refreshAt);
            }
        }

        private async UniTask FindPath(Vector2 destination, List<Vector2> path)
        {
            path.Clear();
            Vector2 start = RbCompo.position;
            if (CanMoveStraightOnMainThread(start, destination))
                path.Add(destination);
            else
                await PathCompo.GetPath(PathAgent.WorldToCell(start), PathAgent.WorldToCell(destination), path, obstacleMask);
        }

        public async UniTask<bool> StartAstarMove(Vector2 destination, CancellationToken token)
        {
            var path = new List<Vector2>();
            await FindPath(destination, path);
            token.ThrowIfCancellationRequested();
            foreach (Vector2 point in path)
            {
                SetDirection((point - RbCompo.position).normalized);
                await UniTask.WaitUntil(() => Vector2.Distance(point, RbCompo.position) <= 0.1f, cancellationToken: token);
                StopAstarMove();
                RbCompo.position = point;
            }
            return path.Count > 0;
        }

        public void StopAstarMove()
        {
            PathCompo.CancelPath();
            SetDirection(Vector2.zero);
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
