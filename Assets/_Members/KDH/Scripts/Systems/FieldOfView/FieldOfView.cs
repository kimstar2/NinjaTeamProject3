using _Members.KDH.Scripts.System;
using UnityEngine;

namespace _Members.KDH.Scripts
{
    public class FieldOfView : MonoBehaviour
    {
        private float _fov = 360f;
        private Mesh mesh;
        private Vector3 _origin = Vector3.zero;

        [SerializeField] private Transform target;
        [SerializeField] private int rayCount = 100;
        [SerializeField] private float viewDistance = 50f;
        [SerializeField] private LayerMask targetLayer;

        private void Start()
        {
            mesh = new Mesh();
            GetComponent<MeshFilter>().mesh = mesh;
        }

        private void LateUpdate()
        {
            float angle = 0f;
            float angleIncrease = _fov / rayCount;
            _origin = target.position;

            Vector3[] vertices = new Vector3[rayCount + 1 + 1];
            Vector2[] uv = new Vector2[vertices.Length];
            int[] triangles = new int[rayCount * 3];

            vertices[0] = _origin;

            int vertexIndex = 1;
            int triangleIndex = 0;
            for (int i = 0; i <= rayCount; i++)
            {
                Vector3 vertex;
                RaycastHit2D raycastHit2D = Physics2D.Raycast(_origin, Utilities.GetVectorFromAngle(angle), viewDistance, targetLayer);
                if (raycastHit2D.collider == null)
                {
                    vertex = _origin + Utilities.GetVectorFromAngle(angle) * viewDistance;
                }
                else
                {
                    vertex = raycastHit2D.point;
                }
                vertices[vertexIndex] = vertex;

                if (i > 0)
                {
                    triangles[triangleIndex + 0] = 0;
                    triangles[triangleIndex + 1] = vertexIndex - 1;
                    triangles[triangleIndex + 2] = vertexIndex;

                    triangleIndex += 3;

                }

                vertexIndex++;
                angle -= angleIncrease;
            }

            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
        }
    }
}
