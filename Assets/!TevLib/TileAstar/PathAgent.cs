using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace _TevLib.TileAstar
{
    public class PathAgent : MonoBehaviour
    {
        [SerializeField] private PathBakeDataSO bakedData;
        [SerializeField] private Collider2D body;

        private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);
        private CancellationTokenSource _cts;
        private int _version;
        private Vector3Int _lastDestination;

        // 탐색용 버퍼: _gate 덕분에 한 번에 한 탐색만 사용하므로 재사용한다
        private readonly PriorityQueue<AstarNode> _openList = new PriorityQueue<AstarNode>();
        private readonly HashSet<Vector3Int> _closedSet = new HashSet<Vector3Int>();
        private readonly Dictionary<Vector3Int, float> _bestG = new Dictionary<Vector3Int, float>();
        private readonly List<AstarNode> _nodePool = new List<AstarNode>();
        private readonly List<Vector3> _waypoints = new List<Vector3>();
        private int _usedNodes;

        public bool PathPending { get; private set; }
        public bool HasPath { get; private set; }
        public bool IsPathStale { get; private set; }
        public Vector2 Center => body.bounds.center;

        private void Awake()
        {
            if (bakedData != null)
                bakedData.InitializeBakeData();
        }

        public void CancelPath()
        {
            _version++;
            _cts?.Cancel();
        }

        public async Task<int> GetPath(Vector3Int startPosition, Vector3Int destination,
            List<Vector2> pointArr, LayerMask obstacleLayer)
        {
            if (pointArr == null)
                throw new ArgumentNullException(nameof(pointArr));

            CancelPath();
            int version = _version;

            await _gate.WaitAsync();
            try
            {
                // 기다리는 동안 더 새로운 요청이 왔거나 오브젝트가 파괴됨
                if (version != _version || this == null)
                    return 0;

                if (HasPath && destination != _lastDestination)
                    IsPathStale = true;

                // 1. 직선으로 갈 수 있으면 A* 생략 (맵 데이터 불필요)
                Vector2 directTarget = ToPivot(new Vector2(destination.x + 0.5f, destination.y + 0.5f));
                if (CanMoveStraight(transform.position, directTarget, obstacleLayer))
                {
                    pointArr.Clear();
                    pointArr.Add(directTarget);
                    return Succeed(destination, pointArr.Count);
                }

                // 2. A*
                if (bakedData == null)
                    return Fail();

                _cts?.Dispose();
                _cts = new CancellationTokenSource();
                CancellationToken ct = _cts.Token;
                PathBakeDataSO map = bakedData;

                PathPending = true;
                bool found = await Task.Run(() => Search(map, startPosition, destination, ct), ct);

                if (ct.IsCancellationRequested || this == null)
                    return 0;

                if (!found)
                    return Fail();

                Smooth(pointArr, obstacleLayer);
                return Succeed(destination, pointArr.Count);
            }
            catch (OperationCanceledException)
            {
                return 0;
            }
            finally
            {
                PathPending = false;
                _gate.Release();
            }
        }

        private int Succeed(Vector3Int destination, int count)
        {
            HasPath = true;
            IsPathStale = false;
            _lastDestination = destination;
            return count;
        }

        private int Fail()
        {
            HasPath = false;
            IsPathStale = false;
            return 0;
        }

        // 작업 스레드에서 실행: Unity 오브젝트 API를 호출하지 않는다
        private bool Search(PathBakeDataSO map, Vector3Int start, Vector3Int destination, CancellationToken ct)
        {
            _waypoints.Clear();

            if (!map.GetNodeIfExist(start, out NodeData startNode) ||
                !map.GetNodeIfExist(destination, out NodeData destNode))
                return false;

            _openList.Clear();
            _closedSet.Clear();
            _bestG.Clear();
            _usedNodes = 0;

            _bestG[startNode.cellPosition] = 0f;
            _openList.Push(RentNode(startNode, null, 0f, destNode.cellPosition));

            while (_openList.Count > 0)
            {
                if (ct.IsCancellationRequested)
                    return false;

                AstarNode current = _openList.Pop();

                // 중복으로 들어간 옛 노드는 여기서 버려진다
                if (!_closedSet.Add(current.cellPosition))
                    continue;

                if (current.nodeData == destNode)
                {
                    for (AstarNode node = current; node != null; node = node.parentNode)
                        _waypoints.Add(node.worldPosition);

                    _waypoints.Reverse();
                    return true;
                }

                foreach (LinkData link in current.nodeData.neighbors)
                {
                    if (_closedSet.Contains(link.endCellPosition))
                        continue;

                    float newG = current.G + link.cost;

                    if (_bestG.TryGetValue(link.endCellPosition, out float oldG) && newG >= oldG)
                        continue;

                    if (!map.GetNodeIfExist(link.endCellPosition, out NodeData next))
                        continue;

                    _bestG[link.endCellPosition] = newG;
                    _openList.Push(RentNode(next, current, newG, destNode.cellPosition));
                }
            }

            return false;
        }

        private AstarNode RentNode(NodeData data, AstarNode parent, float g, Vector3Int destination)
        {
            if (_usedNodes == _nodePool.Count)
                _nodePool.Add(new AstarNode());

            AstarNode node = _nodePool[_usedNodes++];
            node.nodeData = data;
            node.cellPosition = data.cellPosition;
            node.worldPosition = data.worldPosition;
            node.parentNode = parent;
            node.G = g;
            node.F = g + Octile(data.cellPosition, destination);
            return node;
        }

        // 앞에서부터 보이는 지점까지 전진: BoxCast 횟수가 지점 수에 비례
        private void Smooth(List<Vector2> result, LayerMask obstacleLayer)
        {
            result.Clear();
            Vector2 from = transform.position;
            int i = 0;

            while (i < _waypoints.Count)
            {
                int next = i;
                while (next + 1 < _waypoints.Count &&
                       CanMoveStraight(from, ToPivot(_waypoints[next + 1]), obstacleLayer))
                    next++;

                from = ToPivot(_waypoints[next]);
                result.Add(from);
                i = next + 1;
            }
        }

        private Vector2 ToPivot(Vector2 point)
            => point - (Center - (Vector2)transform.position);

        private bool CanMoveStraight(Vector2 start, Vector2 end, LayerMask obstacleMask)
        {
            Vector2 dir = end - start;
            float distance = dir.magnitude;
            if (distance <= 0.0001f)
                return true;

            Vector2 offset = Center - (Vector2)transform.position;
            Vector2 size = body.bounds.size * 0.9f;

            return Physics2D.BoxCast(start + offset, size, 0f, dir / distance, distance, obstacleMask)
                .collider == null;
        }

        private void OnDestroy()
        {
            // 진행 중인 탐색이 Release를 호출할 수 있으므로 _gate는 Dispose하지 않는다
            CancelPath();
        }

        public static Vector3Int WorldToCell(Vector3 worldPosition)
            => new Vector3Int(Mathf.FloorToInt(worldPosition.x), Mathf.FloorToInt(worldPosition.y), 0);

        public static Vector3 CellToWorld(Vector3Int cellPosition)
            => cellPosition;

        // 8방향 격자용 휴리스틱 (직선 1, 대각선 1.414)
        private static float Octile(Vector3Int a, Vector3Int b)
        {
            int dx = Mathf.Abs(a.x - b.x);
            int dy = Mathf.Abs(a.y - b.y);
            return Mathf.Max(dx, dy) + 0.41421356f * Mathf.Min(dx, dy);
        }
    }
}