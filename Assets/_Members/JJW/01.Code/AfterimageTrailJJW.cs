using System.Collections.Generic;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Members.JJW._01.Code
{
    public class AfterimageTrailJJW : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer source;
        [SerializeField] private Material afterimageMaterial;

        [Header("잔상 설정")]
        [SerializeField, Min(0.1f)] private float emissionDuration = 2f;
        [SerializeField, Min(0.01f)] private float spawnInterval = 0.05f;
        [SerializeField, Min(0.01f)] private float weaponSpawnInterval = 0.02f;
        [SerializeField, Min(0.01f), InspectorName("Fade Duration")] private float lifetime = 0.3f;
        [SerializeField, Min(1)] private int poolSize = 30;
        [SerializeField, Min(0f)] private float minDistance = 0.08f;
        [Tooltip("각 잔상의 불투명도. 여러 장이 겹칠수록 진하게 보입니다.")]
        [SerializeField, Range(0f, 1f)] private float afterimageOpacity = 0.055f;

        public float EmissionDuration => Mathf.Max(0.1f, emissionDuration);
        public SpriteRenderer SourceRenderer => source;

        private readonly List<(SpriteRenderer Renderer, float Created)> _images = new();
        private readonly Dictionary<SpriteRenderer, Pose> _weaponPoses = new();
        private PlayerController _playerController;
        private AbstractWeapon _weapon;
        private Transform _poolRoot;
        private float _emissionRemaining;
        private float _spawnTimer;
        private float _weaponTimer;
        private int _activeCount;
        private float _activeSpawnInterval;
        private float _fadeDuration;
        private Vector3 _lastPosition;
        private bool _hasLastPosition;
        public bool IsPlaying => _isPlaying;
        private bool _isPlaying;

        private void Awake()
        {
            _playerController = GetComponentInParent<PlayerController>();
            _poolRoot = new GameObject("AfterimagePoolJJW").transform;
            SceneManager.MoveGameObjectToScene(_poolRoot.gameObject, gameObject.scene);
            EnsurePoolCapacity(GetRequiredPoolSize());
        }

        private int GetRequiredPoolSize()
        {
            float interval = Mathf.Max(0.01f, spawnInterval);
            return Mathf.Max(poolSize, Mathf.CeilToInt(Mathf.Min(EmissionDuration, lifetime) / interval) + 1);
        }

        private void EnsurePoolCapacity(int count)
        {
            while (_images.Count < count)
            {
                GameObject part = new GameObject($"Afterimage_{_images.Count}");
                part.transform.SetParent(_poolRoot, false);
                SpriteRenderer copy = part.AddComponent<SpriteRenderer>();
                copy.enabled = false;
                _images.Add((copy, 0f));
            }
        }

        public void PlayTrail()
        {
            if (!isActiveAndEnabled || source == null || _poolRoot == null) return;

            StopTrail();
            EnsurePoolCapacity(GetRequiredPoolSize());
            _activeSpawnInterval = Mathf.Max(0.01f, spawnInterval);
            _fadeDuration = Mathf.Max(0.01f, lifetime);
            _emissionRemaining = EmissionDuration;
            _spawnTimer = 0f;
            _weaponTimer = 0f;
            _isPlaying = true;
        }

        private void LateUpdate()
        {
            if (!_isPlaying || _poolRoot == null) return;

            float deltaTime = Time.deltaTime;
            if (deltaTime <= 0f) return;

            // 몸과 무기가 각각 찍힌 시점부터 흐려진다. 살아 있는 잔상만 리스트 앞쪽에 둔다.
            for (int i = _activeCount - 1; i >= 0; i--)
            {
                var (part, created) = _images[i];
                float progress = (Time.time - created) / _fadeDuration;
                if (progress >= 1f)
                {
                    part.enabled = false;
                    _images[i] = _images[--_activeCount];
                    _images[_activeCount] = (part, 0f);
                    continue;
                }

                Color color = part.color;
                color.a = Mathf.SmoothStep(afterimageOpacity, 0f, progress);
                part.color = color;
            }

            if (_emissionRemaining > 0f)
                TrySpawnAfterimage(deltaTime);
            _emissionRemaining -= deltaTime;
            if (_emissionRemaining <= 0f && _activeCount == 0) StopTrail();
        }

        private void TrySpawnAfterimage(float deltaTime)
        {
            _spawnTimer -= deltaTime;
            _weaponTimer -= deltaTime;
            if (source == null || !source.enabled || !source.gameObject.activeInHierarchy) return;

            Vector3 position = source.transform.position;
            bool moved = !_hasLastPosition || (position - _lastPosition).sqrMagnitude >= minDistance * minDistance;
            bool captureBody = moved && _spawnTimer <= 0f;
            if (!captureBody && _weaponTimer > 0f) return;

            if (captureBody)
            {
                if (source.sprite != null) SpawnAfterimage(source);
                _lastPosition = position;
                _hasLastPosition = true;
                _spawnTimer = _activeSpawnInterval;
            }

            CaptureWeapon(captureBody);
            _weaponTimer = Mathf.Min(weaponSpawnInterval, _activeSpawnInterval);
        }

        private void CaptureWeapon(bool captureBody)
        {
            var handler = _playerController != null ? _playerController.WeaponHandler : null;
            var current = handler != null ? handler.CurrentWeapon : null;
            if (_weapon != current)
            {
                _weapon = current;
                _weaponPoses.Clear();
            }
            if (current == null || current.WeaponRenderer == null) return;

            // 조준 회전을 제외하고, 제자리에서도 실제로 움직인 손이나 칼날만 기록한다.
            Transform pivot = handler.transform;
            foreach (SpriteRenderer part in current.WeaponRenderer)
            {
                if (part == null || !part.enabled || !part.gameObject.activeInHierarchy
                    || part.sprite == null || part == source) continue;
                Transform tr = part.transform;
                Pose pose = new Pose(pivot.InverseTransformPoint(tr.position),
                    Quaternion.Inverse(pivot.rotation) * tr.rotation);
                if (!captureBody && _weaponPoses.TryGetValue(part, out Pose previous)
                    && (pose.position - previous.position).sqrMagnitude <= minDistance * minDistance
                    && Quaternion.Angle(pose.rotation, previous.rotation) < 5f) continue;

                _weaponPoses[part] = pose;
                SpawnAfterimage(part);
            }
        }

        private void SpawnAfterimage(SpriteRenderer original)
        {
            EnsurePoolCapacity(_activeCount + 1);
            SpriteRenderer copy = _images[_activeCount].Renderer;
            _images[_activeCount++] = (copy, Time.time);

            copy.sprite = original.sprite;
            copy.sharedMaterial = afterimageMaterial != null ? afterimageMaterial : original.sharedMaterial;
            copy.flipX = original.flipX;
            copy.flipY = original.flipY;
            copy.drawMode = original.drawMode;
            copy.size = original.size;
            copy.sortingLayerID = original.sortingLayerID;
            copy.sortingOrder = original.sortingOrder - 1;
            copy.gameObject.layer = original.gameObject.layer;
            copy.transform.SetPositionAndRotation(original.transform.position, original.transform.rotation);
            copy.transform.localScale = original.transform.lossyScale;
            copy.color = new Color(1f, 1f, 1f, afterimageOpacity);
            copy.enabled = true;
        }

        public void StopTrail()
        {
            _isPlaying = false;
            _emissionRemaining = 0f;
            _hasLastPosition = false;
            _weapon = null;
            _weaponPoses.Clear();
            for (int i = 0; i < _activeCount; i++)
            {
                if (_images[i].Renderer != null) _images[i].Renderer.enabled = false;
            }
            _activeCount = 0;
        }

        private void OnDisable()
        {
            StopTrail();
        }

        private void OnDestroy()
        {
            if (_poolRoot != null) Destroy(_poolRoot.gameObject);
        }
    }
}
