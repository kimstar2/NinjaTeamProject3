using DG.Tweening;
using NaughtyAttributes;
using Unity.Cinemachine;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon.Razer
{
    public class RazerAttack : MonoBehaviour
    {
        [SerializeField] private Transform startAttackPosition;
        [SerializeField] private LineRenderer razerPrefab;
        [SerializeField] private float scale;
        
        [Header("Feedback Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private CinemachineImpulseSource impulseSource;
        [SerializeField] private float impulseForce;
        private Tween _razerTween;

        public void Attack(Vector2 dir,float cumulativeTime)
        {
            var razer = Instantiate(razerPrefab,transform);
            razer.SetPosition(0, startAttackPosition.position);
            razer.SetPosition(1, (Vector2)startAttackPosition.position + dir * scale);
            razer.widthMultiplier = cumulativeTime;
            impulseSource.GenerateImpulseWithVelocity(-dir * impulseForce);
            
            _razerTween?.Kill(true);
            _razerTween = DOTween.To(() => razer.widthMultiplier, x => razer.widthMultiplier = x, 0, cumulativeTime)
                .OnComplete(() => Destroy(razer.gameObject));
        }
    }
}