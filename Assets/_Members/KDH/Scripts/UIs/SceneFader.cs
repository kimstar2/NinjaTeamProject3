using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _Members.KDH.Scripts.UI
{
    public class SceneFader : MonoBehaviour
    {
        private static SceneFader _instance;

        private CanvasGroup _canvasGroup;
        private bool _isLoading;

        public static void LoadScene(string sceneName, float duration = 0.5f)
        {
            if (_instance == null) Create();
            if (_instance._isLoading) return;

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
#if UNITY_EDITOR
                Debug.Log($"씬 없음: {sceneName}");
# endif
                return;
            }

            _instance.StartCoroutine(_instance.LoadRoutine(sceneName, duration));
        }

        private static void Create()
        {
            var obj = new GameObject("SceneFader");
            DontDestroyOnLoad(obj);

            var canvas = obj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;
            obj.AddComponent<GraphicRaycaster>();

            var group = obj.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;

            var image = new GameObject("FadeImage").AddComponent<Image>();
            image.transform.SetParent(obj.transform, false);
            image.color = Color.black;

            var rect = image.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            _instance = obj.AddComponent<SceneFader>();
            _instance._canvasGroup = group;
        }

        private IEnumerator LoadRoutine(string sceneName, float duration)
        {
            _isLoading = true;
            _canvasGroup.blocksRaycasts = true;

            // Fade Out (화면이 검게)
            yield return _canvasGroup.DOFade(1f, duration)
                .SetUpdate(true)
                .WaitForCompletion();

            yield return SceneManager.LoadSceneAsync(sceneName);
            yield return null;

            // Fade In (화면이 밝게)
            yield return _canvasGroup.DOFade(0f, duration)
                .SetUpdate(true)
                .WaitForCompletion();

            _canvasGroup.blocksRaycasts = false;
            _isLoading = false;
        }
    }
}