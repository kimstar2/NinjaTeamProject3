using DG.Tweening;
using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    public class Elevator : MonoBehaviour
    {
        private const int ExtinctValue = 0;

        [Header("Components")]
        [SerializeField] private SpriteRenderer[] _sprites;
        [SerializeField] private Collider2D[] doorColliders;

        [Header("Settings")]
        [SerializeField] private float extinctionTime;
        [SerializeField] private Ease ease;

        private void Start()
        {
            foreach (var door in doorColliders)
            {
                door.enabled = true;
            }
        }

        public void Extinction()
        {
            int i = 0;
            foreach (var sprite in _sprites)
            {
                Sequence seq = DOTween.Sequence();

                seq.Append(sprite.DOFade(ExtinctValue, extinctionTime).SetEase(ease));
                doorColliders[i].enabled = false;
                seq.AppendCallback(() => Destroy(gameObject));
            }
        }
    }
}
