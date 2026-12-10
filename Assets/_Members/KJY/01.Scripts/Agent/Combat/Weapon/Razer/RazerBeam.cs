using _Members.KJY._01.Scripts.Utils;
using _TevLib.ServiceLocatorSystem.PoolService;
using DG.Tweening;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon.Razer
{
    [RequireComponent(typeof(LineRenderer))]
    public class RazerBeam : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        private LineRenderer _line;
        private Tween _fade;

        private void Awake()
        {
            _line = GetComponent<LineRenderer>();
        }

        public void ResetItem()
        {
            _line.widthMultiplier = 0f;
        }

        public void Play(Vector2 origin, Vector2 end, float width, TweenMotion motion, IPoolingService pool)
        {
            _line.SetPosition(0, origin);
            _line.SetPosition(1, end);
            _line.widthMultiplier = width;
            _fade = DOTween.To(() => _line.widthMultiplier, value => _line.widthMultiplier = value, 0f, motion.dur)
                .SetEase(motion.ease)
                .OnComplete(() =>
                {
                    _fade = null;
                    pool.Push(this);
                });
        }

        private void OnDisable()
        {
            _fade?.Kill();
            _fade = null;
        }
    }
}
