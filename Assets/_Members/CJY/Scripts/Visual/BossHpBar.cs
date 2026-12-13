using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.CJY.Scripts.Visual
{
    public class BossHpBar : MonoBehaviour
    {
        [field: SerializeField] public BossHealth Health { get; set; }
        [SerializeField] private Slider slider;

        [SerializeField] private float hitTime = 0.15f;
        [SerializeField] private float trailDelay = 0.4f;
        [SerializeField] private float trailTime = 0.5f;
        [SerializeField] private Color trailColor = new(1f, 0.55f, 0.1f);

        private RectTransform _trail;
            
        //private void Start()
        //{
        //    slider.maxValue = Health.MaxHp;
        //    slider.value = Health.CurHp;
        //    CreateTrail();

        //    Health.OnHealthChanged += SetHp;
        //}

        private void OnDestroy()
        {
            if (Health != null) Health.OnHealthChanged -= SetHp;
        }
        
        public void ApplySetting(BossHealth hp)
        {
            Health = hp;

            if (Health == null)
            {
                return;
            }

            slider.maxValue = Health.MaxHp;
            slider.value = Health.CurHp;
            CreateTrail();

            Health.OnHealthChanged += SetHp;
        }

        private void CreateTrail()
        {
            RectTransform fill = slider.fillRect;
            _trail = Instantiate(fill, fill.parent);
            _trail.name = "Trail";
            _trail.anchorMin = Vector2.zero;
            _trail.anchorMax = new Vector2(slider.normalizedValue, 1f);
            _trail.SetSiblingIndex(fill.GetSiblingIndex());
            _trail.GetComponent<Image>().color = trailColor;
        }

        private void SetHp(int hp)
        {
            slider.DOKill();
            slider.DOValue(hp, hitTime).SetLink(gameObject);

            _trail.DOKill();
            _trail.DOAnchorMax(new Vector2((float)hp / Health.MaxHp, 1f), trailTime)
                .SetDelay(trailDelay)
                .SetEase(Ease.OutCubic)
                .SetLink(gameObject);
        }
    }
}
