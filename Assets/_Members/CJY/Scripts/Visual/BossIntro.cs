using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _Members.CJY.Scripts.Visual
{
    public class BossIntro : MonoBehaviour
    {
        [SerializeField] private AbstractBoss boss;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private CanvasGroup healthBar;

        [SerializeField] private float startDelay = 0.5f;
        [SerializeField] private float fadeInTime = 1f;
        [SerializeField] private float holdTime = 0.5f;
        [SerializeField] private float moveTime = 0.8f;
        [SerializeField] private float healthBarFadeTime = 0.8f;
        [SerializeField] private float introScale = 2f;

        private void Awake()
        {
            boss.HoldBattle();
            nameText.text = boss.BossData.Name;
            nameText.alpha = 0f;
            healthBar.alpha = 0f;
        }

        private void Start()
        {
            RectTransform nameRect = nameText.rectTransform;
            RectTransform canvasRect = (RectTransform)nameRect.parent;
            
            Vector2 endPos = nameRect.anchoredPosition;
            Vector3 endScale = nameRect.localScale;

            nameRect.position = canvasRect.TransformPoint(canvasRect.rect.center);
            nameRect.localScale = endScale * introScale;

            DOTween.Sequence()
                .AppendInterval(startDelay)
                .Append(nameText.DOFade(1f, fadeInTime))
                .AppendInterval(holdTime)
                .Append(nameRect.DOAnchorPos(endPos, moveTime).SetEase(Ease.InOutCubic))
                .Join(nameRect.DOScale(endScale, moveTime).SetEase(Ease.InOutCubic))
                .Append(healthBar.DOFade(1f, healthBarFadeTime))
                .OnComplete(boss.StartBattle)
                .SetLink(gameObject);
        }
    }
}
