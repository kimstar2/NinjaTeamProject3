using _Members.KDH.Scripts.UI;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace _Members.JJW._01.Code
{
    public sealed class RushTitleMenu : MonoBehaviour
    {
        [SerializeField] private SoundClipSO tileBGM;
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

            ServiceLocator.GetService<IAudioService>().PlayBgm(tileBGM);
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

        public void StartGame() => SceneFader.LoadScene("KDH");
        public void StartTutorial() => SceneFader.LoadScene("KDH_Tutorial");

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
