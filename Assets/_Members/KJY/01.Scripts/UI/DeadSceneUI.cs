using _Members.KDH.Scripts.UI;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.KJY._01.Scripts.UI
{
    public class DeadSceneUI : MonoBehaviour
    {
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private MMTimeManager timeManager;

        private void OnEnable()
        {
            restartButton.onClick.AddListener(Restart);
            mainMenuButton.onClick.AddListener(ReturnMainMenu);
            restartButton.Select();
            mainMenuButton.Select();
        }

        private void OnDisable()
        {
            restartButton.onClick.RemoveListener(Restart);
            mainMenuButton.onClick.RemoveListener(ReturnMainMenu);

            if (timeManager != null)
                timeManager.ResetTimeScale();
        }

        private void Restart()
        {
            if (!restartButton.interactable) return;

            restartButton.interactable = false;
            timeManager.ResetTimeScale();
            SceneFader.LoadScene("KDH");
            //SceneManager.LoadScene(gameObject.scene.buildIndex);
        }

        private void ReturnMainMenu()
        {
            if (!restartButton.interactable) return;

            restartButton.interactable = false;
            timeManager.ResetTimeScale();
            SceneFader.LoadScene("RushTitle");
        }
    }
}
