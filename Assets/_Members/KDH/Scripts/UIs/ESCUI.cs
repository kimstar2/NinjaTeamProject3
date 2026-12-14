using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _Members.KDH.Scripts.UI
{
    public class ESCUI : MonoBehaviour
    {
        [SerializeField] private GameObject target;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button background;
        [SerializeField] private MMTimeManager timeManager;

        private void Start()
        {
            Time.timeScale = 1;
        }

        private void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                Active();
            }
        }

        private void OnDestroy()
        {
            Time.timeScale = 1;
        }

        private void OnEnable()
        {
            restartButton.onClick.AddListener(Restart);
            mainMenuButton.onClick.AddListener(ReturnMainMenu);
            background.onClick.AddListener(Active);
            restartButton.Select();
            mainMenuButton.Select();
        }
        private void OnDisable()
        {
            restartButton.onClick.RemoveListener(Restart);
            mainMenuButton.onClick.RemoveListener(ReturnMainMenu);
            background.onClick.RemoveListener(Active);

            if (timeManager != null)
                timeManager.ResetTimeScale();
        }

        private void Active()
        {
            target.SetActive(!target.activeSelf);
            ESC(!target.activeSelf);
        }

        private void ESC(bool value)
        {
            if (value)
                Time.timeScale = 1;
            else
                Time.timeScale = 0.05f;
        }

        private void Restart()
        {
            if (!restartButton.interactable) return;

            restartButton.interactable = false;
            if (timeManager != null)
                timeManager.ResetTimeScale();
            SceneFader.LoadScene("KDH");
        }

        private void ReturnMainMenu()
        {
            if (!restartButton.interactable) return;

            restartButton.interactable = false; 
            if (timeManager != null)
                timeManager.ResetTimeScale();
            SceneFader.LoadScene("RushTitle");
        }
    }
}
