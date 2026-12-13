using _Members.CJY.Scripts;
using _Members.CJY.Scripts.Visual;
using System;
using UnityEngine;

namespace _Members.KDH.Scripts.UI
{
    public class BossUI : MonoBehaviour
    {
        public static GameObject[] s_uis;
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

        public static void ToggleUI()
        {
            foreach (var ui in s_uis)
            {
                ui.SetActive(!ui.activeSelf);
            }
        }
    }
}