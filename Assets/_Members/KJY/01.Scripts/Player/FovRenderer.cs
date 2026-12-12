using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Members.KJY._01.Scripts.Player
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(FovModule))]
    public class FovRenderer : MonoBehaviour
    {
        [SerializeField] private Light2D sightLight;
        [SerializeField] private Light2D nearSightLight;
        private const int NearDiscSegments = 32;
        private FovModule _fov;
        private Mesh _mesh;

        
        //배열로 하면 매번 그릴때마다 배열할당이 일어나. 
        //리스트는 Clear를 한다고 해도 재할당이 되는게 아니야. Count 와 
        private readonly List<Vector3> _vertices = new();
        private readonly List<int> _triangles = new();
        
        private void Awake()
        {
            _fov = GetComponent<FovModule>();
            _mesh = new Mesh {name = "FOV Mesh"};
            GetComponent<MeshFilter>().mesh = _mesh;
        }

        private void Start()
        {
            if (sightLight != null)
            {
                sightLight.pointLightOuterRadius = _fov.ViewRadius;
                sightLight.pointLightInnerRadius = _fov.ViewRadius * 0.65f;
                sightLight.pointLightOuterAngle = _fov.ViewAngle;
                sightLight.pointLightInnerAngle = _fov.ViewAngle * 0.65f;
            }

            if (nearSightLight != null)
            {
                nearSightLight.pointLightOuterRadius = _fov.NearRadius;
                nearSightLight.pointLightInnerRadius = _fov.NearRadius * 0.65f;
            }
        }
        
        //Update에서 FOV의 ViewPoint들이 생성될꺼니까 그리는건 Late에서 작업한다.
        private void LateUpdate()
        {
            if (_fov == null) return;
            DrawFieldOfView(_fov.ViewPoints);
            RotateSightLight();
        }

        private void RotateSightLight()
        {
            if (sightLight == null) return; // 기본적으로 상단 방향을 향함
            float z = Vector2.SignedAngle(Vector2.up, _fov.Facing); // up을 Facing을 바라보게 하는 회전각
            sightLight.transform.rotation = Quaternion.Euler(0, 0, z);
        }

        private void DrawFieldOfView(IReadOnlyList<Vector3> points)
        {
            int count = points.Count;
            if (count < 2)
            {
                _mesh.Clear();
                return;
            }
            
            _vertices.Clear();
            _triangles.Clear();
            
            _vertices.Add(transform.InverseTransformPoint(_fov.Origin));
            for(int i = 0; i < count; i++)
                _vertices.Add(transform.InverseTransformPoint(points[i]));

            for (int i = 0; i < count - 1; i++)
            {
                _triangles.Add(0);
                _triangles.Add(i + 1);
                _triangles.Add(i + 2);
            }

            AppendNearDiscSight();
            
            _mesh.Clear();
            _mesh.SetVertices(_vertices);
            _mesh.SetTriangles(_triangles, 0);
            //_mesh.RecalculateNormals(); //이걸 직접 그려서 라이팅을 처리하지 않고, 이건 마스킹용으로만 쓸거라서 
        }

        private void AppendNearDiscSight()
        {
            float nearR = _fov.NearRadius;
            if (nearR <= 0) return;

            int rim = _vertices.Count;

            for (int i = 0; i <= NearDiscSegments; i++)
            {
                float angle = i / (float) NearDiscSegments * (Mathf.PI * 2); 
                Vector3 world = _fov.Origin + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle))* nearR;
                
                _vertices.Add(transform.InverseTransformPoint(world));
            }
            
            for (int i = 0; i < NearDiscSegments; i++)
            {
                _triangles.Add(0);
                _triangles.Add(rim + i);
                _triangles.Add(rim + i + 1);
            }
        }
    }
}