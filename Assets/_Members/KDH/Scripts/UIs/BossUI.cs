using _Members.CJY.Scripts;
using _Members.CJY.Scripts.Visual;
using System;
using UnityEngine;

namespace _Members.KDH.Scripts.UI
{
    public class BossUI : MonoBehaviour
    {
        public static GameObject[] s_uis;

        private BossHealth _bossHealth;
        [SerializeField] private BossHpBar bossHpBar;

        [SerializeField] private GameObject[] uis;

        public event Action onActive;

        private void Awake()
        {
            s_uis = uis;
        }

        private void Start()
        {
            ToggleUI();
        }

        public void ToggleUI()
        {
            foreach (var ui in s_uis)
            {
                ui.SetActive(!ui.activeSelf);
            }

            _bossHealth = FindFirstObjectByType<BossHealth>();
            bossHpBar.ApplySetting(_bossHealth);
        }
    }
}