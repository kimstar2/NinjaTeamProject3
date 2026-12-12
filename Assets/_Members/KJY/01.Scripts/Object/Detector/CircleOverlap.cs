using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Object.Detector
{
    public class CircleOverlap : BaseOverlap
    {
        [SerializeField] private float radius;
        public float Radius => radius;

        public override void Detect()
        {
            Count = Physics2D.OverlapCircle(TargetTransform.position, radius, ContactFilter, Result);
        }

        public int Cast(Vector2 start, Vector2 direction, float distance, List<RaycastHit2D> hits)
        {
            return Physics2D.CircleCast(start, radius, direction, ContactFilter, hits, distance);
        }

        public void SetRadius(float newR)
        {
            radius = newR;
        }

#if UNITY_EDITOR

        private void OnDrawGizmosSelected()
        {
            if (!useDebug) return;
            if (TargetTransform == null) return;
            
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(TargetTransform.position, radius);
        }

#endif
    }
}
