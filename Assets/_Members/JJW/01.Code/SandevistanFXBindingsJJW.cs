using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace _Members.JJW._01.Code
{
    [DefaultExecutionOrder(-1000)]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MMF_Player))]
    public class SandevistanFXBindingsJJW : PlayerSkills
    {
        [SerializeField] private MMF_Player feedbacks;
        [SerializeField] private Light2D spill;
        [SerializeField] private SandevistanAbility ability;
        [SerializeField] private AfterimageTrailJJW trail;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer backdrop;

        [field: Header("산데비스탄 카메라")]
        [field: SerializeField, Range(0f, 0.3f)] public float StartZoom { get; private set; } = 0.1f;
        [field: SerializeField, Range(0f, 0.3f)] public float EndZoom { get; private set; } = 0.15f;
        [field: SerializeField, Min(0f)] public float StartShake { get; private set; } = 0.2f;
        [field: SerializeField, Min(0f)] public float EndShake { get; private set; } = 0.32f;

        private SandevistanCameraJJW _cameraEffect;
        private MMF_MapColorJJW _map;

        public override bool CanReturnToPool => !feedbacks.IsPlaying &&
            (ability == null || !ability.IsActive) && (_cameraEffect == null || !_cameraEffect.IsFollowing(this)) &&
            (trail == null || !trail.IsPlaying);

        private void Awake()
        {
            ConnectTargets();
        }

        private void OnEnable()
        {
            ConnectTargets();
        }

        private void OnTransformParentChanged()
        {
            if (!Application.isPlaying) return;

            if (feedbacks != null && feedbacks.IsPlaying)
            {
                feedbacks.StopFeedbacks();
                feedbacks.RestoreInitialValues();
            }
            StopEffects();
            if (_cameraEffect != null) _cameraEffect.Cancel(this);
            ConnectTargets();
            if (feedbacks != null && ability != null && body != null && backdrop != null)
                feedbacks.Initialization();
        }

        public bool ConnectTargets()
        {
            MMF_Player nextFeedbacks = GetComponent<MMF_Player>();
            SandevistanAbility nextAbility = GetComponentInParent<SandevistanAbility>(true);
            AfterimageTrailJJW nextTrail = nextAbility != null
                ? nextAbility.GetComponent<AfterimageTrailJJW>()
                : null;
            SpriteRenderer nextBody = nextTrail != null ? nextTrail.SourceRenderer : null;
            SpriteRenderer nextBackdrop = FindBackdrop();

            bool changed = feedbacks != nextFeedbacks || ability != nextAbility
                || trail != nextTrail || body != nextBody || backdrop != nextBackdrop;
            feedbacks = nextFeedbacks;
            ability = nextAbility;
            trail = nextTrail;
            body = nextBody;
            backdrop = nextBackdrop;

            if (feedbacks == null || feedbacks.FeedbacksList == null) return changed;

            foreach (MMF_Feedback feedback in feedbacks.FeedbacksList)
            {
                // 시네머신에서 줌과 흔들림을 같이 처리한다. FEEL 수신기가 있는 씬에서도 한 번만 흔든다.
                if (Application.isPlaying && feedback is MMF_CameraShake shake)
                {
                    shake.Active = false;
                }
                else if (feedback is MMF_SpriteRenderer spriteFeedback
                    && spriteFeedback.BoundSpriteRenderer != body)
                {
                    spriteFeedback.BoundSpriteRenderer = body;
                    changed = true;
                }
                else if (feedback is MMF_MapColorJJW mapFeedback)
                {
                    _map = mapFeedback;
                    if (mapFeedback.TargetRenderer == backdrop) continue;
                    mapFeedback.TargetRenderer = backdrop;
                    changed = true;
                }
            }
            return changed;
        }

        private SpriteRenderer FindBackdrop()
        {
            if (backdrop != null && backdrop.gameObject.scene == gameObject.scene
                && HasEffectMaterial(backdrop))
                return backdrop;

            if (!gameObject.scene.IsValid()) return null;

            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
            {
                foreach (SpriteRenderer candidate in root.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    if (candidate.name == "SandevistanBackdropJJW" && HasEffectMaterial(candidate))
                        return candidate;
                }
            }
            return null;
        }

        private static bool HasEffectMaterial(SpriteRenderer renderer)
        {
            return renderer.sharedMaterial != null
                && renderer.sharedMaterial.HasProperty("_EffectAmount");
        }

        // FEEL의 시작과 종료 이벤트가 능력과 잔상 지속 시간을 관리한다.
        protected override void OnUseSkill() => feedbacks.PlayFeedbacks();

        public void PlayEffects()
        {
            if (!isActiveAndEnabled) return;
            if (ability == null || trail == null)
            {
                Debug.LogWarning("시간 정지 강탈에 필요한 능력 또는 잔상 컴포넌트가 없습니다.", this);
                return;
            }

            ability.Activate();
            if (!ability.IsActive) return;

            if (spill != null) spill.enabled = true;
            float duration = trail.EmissionDuration;
            _map?.Follow(ability, duration);
            feedbacks.ComputeCachedTotalDuration();
            trail.PlayTrail();
            _cameraEffect = SandevistanCameraJJW.Begin(this, duration);
        }

        public void StopEffects()
        {
            // FEEL은 완료 시에도 StopEffects를 호출한다. 정상 종료의 줌아웃과 잔상 페이드는 유지한다.
            if (spill != null) spill.enabled = false;
            bool interrupted = ability != null && ability.IsActive;
            if (ability != null) ability.Deactivate();
            _map?.ClearBackdrop();
            if (interrupted)
            {
                if (_cameraEffect != null) _cameraEffect.Cancel(this);
                if (trail != null) trail.StopTrail();
            }
        }

        private void OnDisable()
        {
            if (!Application.isPlaying) return;
            StopEffects();
            if (_cameraEffect != null) _cameraEffect.Cancel(this);
            if (trail != null) trail.StopTrail();
        }
    }

#if UNITY_EDITOR
    [InitializeOnLoad]
    internal static class SandevistanFXBindingsJJWEditor
    {
        private static bool _refreshQueued;

        static SandevistanFXBindingsJJWEditor()
        {
            EditorApplication.hierarchyChanged += QueueRefresh;
            Undo.undoRedoPerformed += QueueRefresh;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
            QueueRefresh();
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode) QueueRefresh();
        }

        private static void QueueRefresh()
        {
            if (_refreshQueued) return;
            _refreshQueued = true;
            EditorApplication.delayCall += Refresh;
        }

        private static void Refresh()
        {
            _refreshQueued = false;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                QueueRefresh();
                return;
            }

            foreach (SandevistanFXBindingsJJW bindings in Object.FindObjectsByType<SandevistanFXBindingsJJW>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (EditorUtility.IsPersistent(bindings) || !bindings.gameObject.scene.IsValid()
                    || !bindings.gameObject.scene.isLoaded
                    || EditorSceneManager.IsPreviewScene(bindings.gameObject.scene))
                    continue;
                if (!bindings.ConnectTargets()) continue;

                MMF_Player player = bindings.GetComponent<MMF_Player>();
                EditorUtility.SetDirty(bindings);
                if (PrefabUtility.IsPartOfPrefabInstance(bindings))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(bindings);
                if (player != null)
                {
                    EditorUtility.SetDirty(player);
                    if (PrefabUtility.IsPartOfPrefabInstance(player))
                        PrefabUtility.RecordPrefabInstancePropertyModifications(player);
                }
                EditorSceneManager.MarkSceneDirty(bindings.gameObject.scene);
            }
        }
    }
#endif
}
