using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Members.KJY._01.Scripts.UI
{
    public class DeadSceneUI : MonoBehaviour
    {
        [SerializeField] private Button restartButton;
        [SerializeField] private MMTimeManager timeManager;

        private void OnEnable()
        {
            restartButton.onClick.AddListener(Restart);
            restartButton.Select();
        }

        private void OnDisable()
        {
            restartButton.onClick.RemoveListener(Restart);
            if (timeManager != null)
                timeManager.ResetTimeScale();
        }

        private void Restart()
        {
            if (!restartButton.interactable) return;

            restartButton.interactable = false;
            timeManager.ResetTimeScale();
            SceneManager.LoadScene(gameObject.scene.buildIndex);
        }
    }
}
