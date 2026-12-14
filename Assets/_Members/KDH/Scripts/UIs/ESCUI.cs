using _Members.KJY._01.Scripts.MainSystem;
using _Members.KJY._01.Scripts.Player;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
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

        private PlayerInputSO _input;
        private float _previousSpeed;
        private bool _resumeManager;
        private bool _paused;
        private bool _leaving;

        private void OnEnable()
        {
            restartButton.onClick.AddListener(Restart);
            mainMenuButton.onClick.AddListener(ReturnMainMenu);
            background.onClick.AddListener(TogglePause);
        }

        private void OnDisable()
        {
            restartButton.onClick.RemoveListener(Restart);
            mainMenuButton.onClick.RemoveListener(ReturnMainMenu);
            background.onClick.RemoveListener(TogglePause);

            if (_paused) Resume();
            if (_leaving)
            {
                if (timeManager != null) timeManager.ResetTimeScale();
                Time.timeScale = 1f;
                _leaving = false;
            }
        }

        private void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                TogglePause();
        }

        private void TogglePause()
        {
            if (_leaving) return;
            if (_paused)
            {
                Resume();
                return;
            }

            var player = FindFirstObjectByType<PlayerController>();
            if (player == null || !player.isActiveAndEnabled || player.IsDead) return;

            _input = player.PlayerInput;
            _input.SetPaused(true);
            _paused = true;
            _previousSpeed = Time.timeScale;
            // MMTimeManager는 일시정지 중에도 실제 시간으로 감속 시간을 차감한다.
            _resumeManager = timeManager != null && timeManager.enabled;
            if (_resumeManager) timeManager.enabled = false;
            Time.timeScale = 0f;
            target.SetActive(true);
            restartButton.Select();
        }

        private void Resume()
        {
            _paused = false;
            if (target != null) target.SetActive(false);
            Time.timeScale = _previousSpeed;
            if (_resumeManager && timeManager != null) timeManager.enabled = true;
            if (_input != null) _input.SetPaused(false);
        }

        private void Restart() => Leave(SceneManager.GetActiveScene().name);

        private void ReturnMainMenu() => Leave("RushTitle");

        private void Leave(string sceneName)
        {
            if (!_paused || _leaving || !Application.CanStreamedLevelBeLoaded(sceneName)) return;

            _leaving = true;
            SceneFader.LoadScene(sceneName);
        }
    }
}
