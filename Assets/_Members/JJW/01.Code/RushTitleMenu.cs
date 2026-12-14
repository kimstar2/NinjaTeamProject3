using _Members.KDH.Scripts.UI;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _Members.JJW._01.Code
{
    public sealed class RushTitleMenu : MonoBehaviour
    {
        [SerializeField] private SoundClipSO tileBGM;
        [SerializeField] private CanvasGroup titleGroup;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Slider masterSlider;

        private bool _leaving;
        private bool _settingsOpen;
        private GameObject _previousSelection;

        private void OnEnable()
        {
            ServiceLocator.GetService<IAudioService>().PlayBgm(tileBGM);
        }

        // SettingUI가 클릭과 ESC를 모두 처리한 뒤 타이틀의 입력과 선택만 전환한다.
        private void LateUpdate()
        {
            bool open = settingsPanel.activeInHierarchy;
            if (_settingsOpen == open) return;

            _settingsOpen = open;
            EventSystem events = EventSystem.current;
            if (open)
                _previousSelection = events.currentSelectedGameObject;

            titleGroup.interactable = !open;
            titleGroup.blocksRaycasts = !open;

            if (open)
                masterSlider.Select();
            else
                events.SetSelectedGameObject(_previousSelection != null ? _previousSelection : events.firstSelectedGameObject);
        }

        public void StartGame()
        {
            if (!settingsPanel.activeInHierarchy) SceneFader.LoadScene("KDH");
        }

        public void StartTutorial()
        {
            if (!settingsPanel.activeInHierarchy) SceneFader.LoadScene("KDH_Tutorial");
        }

        public void QuitGame()
        {
            if (_leaving || settingsPanel.activeInHierarchy) return;
            _leaving = true;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
