using System.Collections.Generic;
using _Members.KJY._01.Scripts.Agent;
using _TevLib.ModuleSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player
{
    public class FovModule : MonoModule
    {
        private readonly struct ViewCastInfo
        {
            public readonly bool Hit;
            public readonly Vector2 Point;
            public readonly float Dist;
            public readonly float Angle;
            
            public ViewCastInfo(bool hit, Vector2 point, float dist, float angle)
            {
                Hit = hit;
                Point = point;
                Dist = dist;
                Angle = angle;
            }
        }

        private readonly struct EdgeInfo
        {
            public readonly Vector2 PointA, PointB;
            public readonly bool HasPointA, HasPointB;

            public EdgeInfo(Vector2 pointA, bool hasA, Vector2 pointB, bool hasB)
            {
                PointA = pointA;
                HasPointA = hasA;
                PointB = pointB;
                HasPointB = hasB;
            }
        }
        
        [Header("시야 범위")]
        [SerializeField] private float viewRadius = 6f;

        [SerializeField] private float nearRadius = 1.8f;
        [Range(0f,360f),SerializeField] private float viewAngle = 140f;
        
        [Header("시야 검출 값")]
        [SerializeField] private LayerMask whatIsObstacle;
        [SerializeField] private float meshResolution = 1f; // 1도당 발사될 레이의 갯수
        
        [Tooltip("경계를 이진 분할로 다듬는 횟수")]
        [SerializeField] private int edgeResolveIterations = 4;
        [Tooltip("경계로 판단할 2개의 Raycast간의 임계치")]
        [SerializeField] private float edgeDistanceThreshold = 0.5f;
        
        private AbstractAgent _agent;
        
        private readonly List<Vector3> _viewPoints = new List<Vector3>();
        public IReadOnlyList<Vector3> ViewPoints => _viewPoints; // 렌더러가 읽을 값 , 렌더러는 값을 변화시키면 안된다.

        public Vector3 Origin => transform.position;
        
        public float ViewRadius => viewRadius;
        public float NearRadius => nearRadius;
        public float ViewAngle => viewAngle;
        public Vector2 Facing => GetFacingDirection();
        
        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _agent = owner as AbstractAgent;
        }

        private void Update()
        {
            Scan();
        }

        private void Scan()
        {
            CalculateViewPoints();
        }

        private void CalculateViewPoints()
        {
            float centerAngle = AngleFromDir(GetFacingDirection());
            int rayCount = Mathf.Max(1, Mathf.RoundToInt(viewAngle * meshResolution));
            float angleStep = viewAngle / rayCount;
            float startAngle = centerAngle - viewAngle * 0.5f;
            
            _viewPoints.Clear();

            ViewCastInfo prevCast = default;
            
            for (int i = 0; i <= rayCount; i++)
            {
                float angle = startAngle + angleStep * i;
                ViewCastInfo castInfo = ViewCast(angle);
                
                if (i > 0) // 이전의 쏜 레이가 있다
                {
                    bool thresholdExceeded = Mathf.Abs(prevCast.Dist - castInfo.Dist) > edgeDistanceThreshold;

                    if (prevCast.Hit != castInfo.Hit || (prevCast.Hit && thresholdExceeded))
                    {
                        EdgeInfo edge = FindEdge(prevCast, castInfo);
                        if (edge.HasPointA) _viewPoints.Add(edge.PointA);
                        if (edge.HasPointB) _viewPoints.Add(edge.PointB);
                    }
                }
                
                _viewPoints.Add(castInfo.Point);
                prevCast = castInfo;
            }
        }

        private EdgeInfo FindEdge(ViewCastInfo minCast, ViewCastInfo maxCast)
        {
            float minAngle = minCast.Angle;
            float maxAngle = maxCast.Angle;
            bool hasMin = false , hasMax = false;
            Vector2 minPoint = minCast.Point;
            Vector2 maxPoint = maxCast.Point;
            
            
            for (int i = 0; i < edgeResolveIterations; i++)
            {
                float angle = (minAngle + maxAngle) * 0.5f;
                ViewCastInfo cast = ViewCast(angle);
                
                bool thresholdExceeded = Mathf.Abs(minCast.Dist - cast.Dist) > edgeDistanceThreshold;

                if (cast.Hit == minCast.Hit && !thresholdExceeded) // 둘다 정보가 같고 임계도 아니라면
                {
                    minAngle = angle; // 땡기
                    minPoint = cast.Point; // minPoint 얘로 땡기
                    hasMin = true; // Min 잇어용
                }
                else
                {
                    maxAngle = angle;
                    maxPoint = cast.Point;
                    hasMax = true;
                }
            }
            return new EdgeInfo(minPoint, hasMin , maxPoint , hasMax);
        }

        private ViewCastInfo ViewCast(float globalAngleDeg)
        {
            Vector2 dir = DirFormAngle(globalAngleDeg);
            
            RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, viewRadius, whatIsObstacle);
            
            if (hit.collider != null)
                return new  ViewCastInfo(true, hit.point, hit.distance, globalAngleDeg);
            
            return new  ViewCastInfo(false, (Vector2)Origin + dir * viewRadius
                , viewRadius, globalAngleDeg);
        }

        #region Helper methods 
        private static float AngleFromDir(Vector2 dir)
        {
            return Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        }

        private static Vector2 DirFormAngle(float angleDeg)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        }
        
        
        private Vector2 GetFacingDirection()
        {
            Vector2 facing = _agent != null ? _agent.FacingDirection : transform.up;
            return facing.normalized;
        }
        
        #endregion

        #region Debug region
        
        #if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, viewRadius);
            
            Vector3 origin = transform.position;
            Vector2 facing = Application.isPlaying ? GetFacingDirection() : transform.up;
            
            float center = AngleFromDir(facing); // 중심 각
            Vector3 left =DirFormAngle(center - viewAngle * 0.5f);
            Vector3 right = DirFormAngle(center + viewAngle * 0.5f);
            
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origin, origin + right * viewRadius);
            Gizmos.DrawLine(origin, origin + left * viewRadius);

            if (Application.isPlaying)
            {
                Gizmos.color = Color.green;

                foreach (Vector3 point in _viewPoints)
                    Gizmos.DrawLine(Origin,point);
            }
        }
#endif

        #endregion
    }
}