using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Members.JJW._01.Code
{
    public sealed class RushTitleMenu : MonoBehaviour
    {
        [SerializeField] private RawImage logo;

        // 원본 GIF는 40ms 간격으로 0 → 70 → 1 순서로 반복된다.
        private const int Columns = 8;
        private const int Rows = 9;
        private const int LastFrame = 70;
        private const int FramesPerSecond = 25;
        private double _started;
        private int _frame = -1;
        private bool _leaving;

        private void OnEnable()
        {
            _started = Time.unscaledTimeAsDouble;
            _frame = -1;
        }

        private void Update()
        {
            int step = (int)((Time.unscaledTimeAsDouble - _started) * FramesPerSecond) % (LastFrame * 2);
            int frame = LastFrame - Mathf.Abs(step - LastFrame);
            if (frame == _frame) return;

            _frame = frame;
            logo.uvRect = new Rect((frame % Columns) / (float)Columns,
                (Rows - 1 - frame / Columns) / (float)Rows, 1f / Columns, 1f / Rows);
        }

        public void StartGame() => OpenScene("KDH");
        public void StartTutorial() => OpenScene("KDH_Tutorial");

        private void OpenScene(string sceneName)
        {
            if (_leaving) return;
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"빌드 씬 목록에서 {sceneName} 씬을 찾을 수 없습니다.", this);
                return;
            }

            _leaving = true;
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        }

        public void QuitGame()
        {
            if (_leaving) return;
            _leaving = true;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
