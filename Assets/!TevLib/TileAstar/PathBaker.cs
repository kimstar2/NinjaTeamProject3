
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace _TevLib.TileAstar
{
    public class PathBaker : MonoBehaviour
    {
        [field: SerializeField] public Tilemap GroundMap { get;  set; }
        [field: SerializeField] public Tilemap WallMap { get; set; }
        [field: SerializeField] public Tilemap ObstaclesMap { get; set; }
        [SerializeField] private PathBakeDataSO bakedData;

        [SerializeField] private bool isDrawGizmo = true;
        [SerializeField] private bool isCornerCheck = true;
        [SerializeField] private Color nodeColor , edgeColor;

        [ContextMenu("Bake Map")]
        public void BakeMap()
        {
            if (GroundMap == null || ObstaclesMap == null || WallMap == null || bakedData == null)
            {
                Debug.Log("필수 에셋이 할당되어 있지 않습니다.");
                return;
            }

            WritePointData(); // 포인트 데이터 기록
            RecordNeighbors(); // 이웃들 기록
            WriteIfUnityEditor(); // 유니티 에디터일 경우
        }

        private void Awake()
        {
            bakedData?.InitializeBakeData(); // 딕셔너리 만들기
        }

        private void WritePointData()
        {
            bakedData.ClearPoint();
            GroundMap.CompressBounds();
            
            BoundsInt mapBounds = GroundMap.cellBounds;

            for (int x = mapBounds.xMin; x < mapBounds.xMax; x++)
            {
                for (int y = mapBounds.yMin; y < mapBounds.yMax; y++)
                {
                    Vector3Int cellPosition = new Vector3Int(x, y, 0);
                    if (CanMovePosition(cellPosition))
                        AddPoint(cellPosition);
                }
            }
            
            bakedData.InitializeBakeData();
        }
        
        private void AddPoint(Vector3Int cellPosition)
        {
            Vector3 worldPosition = GroundMap.GetCellCenterWorld(cellPosition);
            bakedData.AddPoint(worldPosition, cellPosition);
        }

        private bool CanMovePosition(Vector3Int cellPosition)
        {
            bool hasObstacle = ObstaclesMap.HasTile(cellPosition); // 해당 셀에 장애물이 있는가?
            bool hasWall = WallMap.HasTile(cellPosition); // 해당 셀에 장애물이 있는가?
            bool hasGround = GroundMap.HasTile(cellPosition); // 해당 셀에 땅이 있는가?
            
            return !hasObstacle && hasGround && !hasWall;
        }

        private void RecordNeighbors()
        {
            foreach (NodeData node in bakedData.points)
            {
                node.neighbors.Clear();

                for (int x = -1; x<= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        if (x == 0 && y == 0) continue;
                        
                        Vector3Int nextPoint = new Vector3Int(x,y) + node.cellPosition;
                        if (bakedData.GetNodeIfExist(nextPoint, out NodeData adjacentNode))
                        {
                            if (CheckCorner(nextPoint, node.cellPosition))
                                node.AddNeighbor(adjacentNode);
                        }
                    }
                }
            }
        }

        private bool CheckCorner(Vector3Int nextPoint, Vector3Int currentPoint)
        {
            if (!isCornerCheck) return true;
            
            return CanMovePosition(new Vector3Int(nextPoint.x, currentPoint.y)) // 대각선 위-> 아래
                && CanMovePosition(new Vector3Int(currentPoint.x, nextPoint.y)); // 아래 -> 위
        }

        private void WriteIfUnityEditor()
        {
            #if UNITY_EDITOR
            EditorUtility.SetDirty(bakedData);
            AssetDatabase.SaveAssets();
            #endif
        }

        private void OnDrawGizmosSelected()
        {
            if (!isDrawGizmo) return;
            if (bakedData == null) return;

            foreach (NodeData nodeData in bakedData.points)
            {
                Gizmos.color = nodeColor;
                Gizmos.DrawWireSphere(nodeData.worldPosition, 0.2f);

                foreach (LinkData link in nodeData.neighbors)
                {
                    Gizmos.color = edgeColor;
                    DrawArrowGizmo(link.startPosition, link.endPosition);
                }
            }
        }

        private void DrawArrowGizmo(Vector3 start, Vector3 end)
        {
            Vector3 dir = end - start;

            Vector3 normalDir = dir.normalized;
            Vector3 arrowStart = end - normalDir * 0.25f;
            Vector3 arrowEnd = end - normalDir * 0.15f;
            const float arrowSize = 0.05f;
            
            Vector3 triangleA = arrowStart + (Quaternion.Euler(0,0,-90f) * normalDir) * arrowSize;
            Vector3 triangleB = arrowStart + (Quaternion.Euler(0,0,90f) * normalDir) * arrowSize;
            
            Gizmos.DrawLine(start, arrowEnd);
            Gizmos.DrawLine(triangleA, arrowEnd);
            Gizmos.DrawLine(triangleB, arrowEnd);
            Gizmos.DrawLine(triangleA, triangleB);
            
        }
    }
}