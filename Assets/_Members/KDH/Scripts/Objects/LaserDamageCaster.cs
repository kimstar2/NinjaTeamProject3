using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Player;
using _TevLib.FeedbackSystem;
using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    internal class LaserDamageCaster : MonoBehaviour
    {
        private FeedbackPlayer _feedback;
        [SerializeField] private float laserDamage;

        private void Start()
        {
            _feedback = GetComponentInChildren<FeedbackPlayer>();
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
