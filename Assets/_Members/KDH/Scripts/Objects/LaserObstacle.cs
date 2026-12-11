using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Player;
using _TevLib.FeedbackSystem;
using System.Collections.Generic;
using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    public class LaserObstacle : MonoBehaviour
    {
        private FeedbackPlayer _feedback;
        [SerializeField] private float laserDamage;
        [SerializeField] private float detectRange;
        [SerializeField] private LayerMask obstacleLayer;
        [SerializeField] private EdgeCollider2D laserCollider;
        [SerializeField] private LineRenderer lineRenderer;

        private void Start()
        {
            _feedback = GetComponentInChildren<FeedbackPlayer>();

            if (TryFindTarget(out Vector3 endPos))
            {
                CreateLine(transform.position, endPos);

                List<Vector2> points = new List<Vector2>()
                {
                    laserCollider.transform.InverseTransformPoint(transform.position),
                    laserCollider.transform.InverseTransformPoint(endPos)
                };

                laserCollider.SetPoints(points);
            }
            else
            {
                lineRenderer.enabled = false;
            }
        }

        private bool TryFindTarget(out Vector3 endPos)
        {
            endPos = default;
            float closest = float.MaxValue;
            bool found = false;

            Collider2D[] colls = Physics2D.OverlapCircleAll(transform.position, detectRange, obstacleLayer);

            foreach (var coll in colls)
            {
                if (coll.TryGetComponent(out LaserObstacle other))
                {
                    if (other == this) continue;

                    float dist = (other.transform.position - transform.position).sqrMagnitude;
                    if (dist < closest)
                    {
                        closest = dist;
                        endPos = other.transform.position;
                        found = true;
                    }
                }
            }

            return found;
        }

        private void CreateLine(Vector3 start, Vector3 end)
        {
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, start);
            lineRenderer.SetPosition(1, end);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.TryGetComponent<PlayerController>(out var _)) return;

            var healthCompo = collision.GetComponentInChildren<HealthCompo>();

            healthCompo.TakeDamage(laserDamage);
            _feedback.PlayAllFeedback();
        }
    }
}