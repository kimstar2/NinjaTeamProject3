using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Members.KJY._01.Scripts.UI
{
    public class DeadSceneUI : MonoBehaviour
    {
        [SerializeField] private Button restartButton;

        private void OnEnable()
        {
            restartButton.onClick.AddListener(Restart);
            restartButton.Select();
        }

        private void OnDisable()
        {
            restartButton.onClick.RemoveListener(Restart);
        }

        private void Restart()
        {
            if (!restartButton.interactable) return;

            restartButton.interactable = false;
            SceneManager.LoadScene(gameObject.scene.buildIndex);
        }
    }
}
