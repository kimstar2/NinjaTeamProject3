using UnityEngine;

namespace _Members.KJY._01.Scripts.Object.Detector
{
    public class BoxOverlap : BaseOverlap
    {
        [Tooltip("Full width (X) and height (Y) in world units before rotation.")]
        [SerializeField] private Vector2 boxSize;
        [Tooltip("World-space rotation in degrees around Z.")]
        [SerializeField] private float angle;
        [Tooltip("Grow the result buffer when a query fills it.")]
        [SerializeField] private bool collectAll;

        public void SetWorldBox(Vector2 center, Vector2 size, float angleDegrees)
        {
            TargetTransform.position = new Vector3(center.x, center.y, TargetTransform.position.z);
            boxSize = size;
            angle = angleDegrees;
        }

        public override void Detect()
        {
            while (true)
            {
                Count = Physics2D.OverlapBox(TargetTransform.position, boxSize, angle, ContactFilter, Result);
                if (!collectAll || Count < Result.Length) return;

                Result = new Collider2D[Mathf.Max(1, Result.Length * 2)];
            }
        }

        public void SetSize(Vector2 size)
        {
            boxSize = size;
        }

#if UNITY_EDITOR

        private void OnDrawGizmosSelected()
        {
            if (!useDebug) return;
            if (TargetTransform == null) return;
            
            Matrix4x4 previousMatrix = Gizmos.matrix;
            Color previousColor = Gizmos.color;
            Gizmos.matrix = Matrix4x4.TRS(TargetTransform.position, Quaternion.Euler(0f, 0f, angle), Vector3.one);
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireCube(Vector3.zero, boxSize);
            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }

#endif
    }
}
