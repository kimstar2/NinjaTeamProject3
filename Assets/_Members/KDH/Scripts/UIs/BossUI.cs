using _Members.CJY.Scripts;
using _Members.CJY.Scripts.Visual;
using System;
using TMPro;
using UnityEngine;

namespace _Members.KDH.Scripts.UI
{
    public class BossUI : MonoBehaviour
    {
        public static GameObject[] s_uis;

        private BossHealth _bossHealth;
        [SerializeField] private BossHpBar bossHpBar;
        [SerializeField] private TextMeshProUGUI bossHPText;
        [SerializeField] private GameObject[] uis;

        public event Action onActive;

        private void Awake()
        {
            s_uis = uis;
        }

        private void Start()
        {
            ActiveBossUI(false);
        }

        public void ActiveBossUI(bool active)
        {
            foreach (var ui in s_uis)
            {
                ui.SetActive(active);
            }

            _bossHealth = FindFirstObjectByType<BossHealth>();
            if (_bossHealth != null)
            {
                _bossHealth.BossHpText = bossHPText;
                bossHpBar.ApplySetting(_bossHealth);
                _bossHealth.BossHpText.SetText($"{_bossHealth.CurHp} / {_bossHealth.MaxHp}");
            }
        }
    }
}