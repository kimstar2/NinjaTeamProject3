using System.Collections.Generic;
using _Members.KJY._01.Scripts.Player;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
using UnityEngine.SceneManagement;

namespace _Members.JJW._01.Code
{
    public sealed class IcathianRainJJW : PlayerSkills
    {
        [SerializeField] private SkillGuides guides = new();
        [SerializeField] private DetectEnemy detector;
        [SerializeField] private SpriteRenderer leftFire;
        [SerializeField] private SpriteRenderer rightFire;
        [SerializeField] private PoolItemSO missileItem;
        [SerializeField, Min(1)] private int damagePerMissile = 10;
        [SerializeField, Min(0f)] private float chargeTime = 0.06f;
        [SerializeField, Min(0.01f)] private float waveInterval = 0.08f;

        [SerializeField] private SoundClipSO[] waveSounds;
        private const int WaveCount = 3;
        private const float FlashDuration = 0.065f;
        private float _flashStart;
        private float _lockStart;
        private readonly List<IcathianMissileJJW> _flying = new(30);
        private PlayerController _caster;
        private SandevistanAbility _sandevistan;
        private ComboStatApplier _combo;
        private IPoolingService _pool;
        private Pool _localPool;
        private GameObject _poolRoot;
        private MissileTarget[] _targets;
        private const float TargetWaitDuration = 3f;
        private const float ScanInterval = 0.1f;
        private float _targetDeadline;
        private float _nextScanTime;
        private int _wave;
        private float _nextWaveTime;

        public override bool CanReturnToPool => _targetDeadline == 0f && _flying.Count == 0;

        private void OnEnable()
        {
            BindPlayer();
        }

        private void OnTransformParentChanged()
        {
            if (!isActiveAndEnabled)
                return;

            EndCast();
            BindPlayer();
        }

        private void BindPlayer()
        {
            _caster = GetComponentInParent<PlayerController>();
            _sandevistan = _caster != null ? _caster.GetComponent<SandevistanAbility>() : null;
            if (_caster == null)
                return;

            transform.localPosition = Vector3.zero;
            transform.localScale = Vector3.one;
            FollowAim();
        }

        private void FollowAim()
        {
            var handler = _caster.WeaponHandler;
            transform.rotation = handler != null ? handler.transform.rotation : _caster.transform.rotation;
        }

        protected override void OnUseSkill() => TryCast();

        public void TryCast()
        {
            if (!isActiveAndEnabled || _targetDeadline > 0f || _caster == null || _caster.IsDead)
                return;

            _targetDeadline = Time.time + TargetWaitDuration;
            TryLockTargets();
        }

        private void TryLockTargets()
        {
            detector.OnDetectEnemy();
            if (detector.Selected.Length == 0)
            {
                _nextScanTime = Time.time + ScanInterval;
                return;
            }

            if (_poolRoot == null)
            {
                _localPool = null;
                _pool = ServiceLocator.GetService<IPoolingService>();
            }

            _combo = _caster.GetModule<ComboStatApplier>();
            _targets = detector.Selected;
            foreach (var target in _targets)
                target.TrackDeath();

            _lockStart = Time.time;
            _wave = 0;
            _nextWaveTime = Time.time + chargeTime;
            _flashStart = Time.time;
            leftFire.color = rightFire.color = Color.white;
            leftFire.enabled = rightFire.enabled = true;
        }

        private void LateUpdate()
        {
            if (_targetDeadline == 0f) return;
            if (_caster == null || _caster.IsDead)
            {
                EndCast();
                return;
            }

            FollowAim();
            if (_targets == null)
            {
                if (Time.time > _targetDeadline)
                    EndCast();
                else if (Time.time >= _nextScanTime || _targetDeadline - Time.time < ScanInterval)
                    TryLockTargets();
                return;
            }

            if (_wave < WaveCount && Time.time >= _nextWaveTime)
            {
                leftFire.enabled = rightFire.enabled = false;
                if (_wave == 0 && Time.time <= _targetDeadline &&
                    !System.Array.Exists(_targets, target => target.IsAlive))
                {
                    ClearTargets();
                    TryLockTargets();
                    return;
                }
                if (!LaunchWave())
                {
                    EndCast();
                    return;
                }

                if (waveSounds != null && _wave < waveSounds.Length && waveSounds[_wave] != null)
                    ServiceLocator.GetService<IAudioService>()?.PlaySfx(waveSounds[_wave]);
                _wave++;
                _nextWaveTime = Time.time + waveInterval;
            }

            // 발사 초반에만 실제로 선택된 적을 표시한다. 정지 중에도 표시는 사라진다.
            float lockProgress = (Time.time - _lockStart) / (chargeTime + 0.38f);
            if (lockProgress < 1f)
                guides.Lock(transform, _targets, lockProgress);
            else
                guides.Clear();

            UpdateFlash();
            bool frozen = _sandevistan != null && _sandevistan.IsActive;
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                var missile = _flying[i];
                if (missile.Advance(damagePerMissile, _combo, frozen))
                    continue;

                _flying.RemoveAt(i);
                ReturnMissile(missile);
            }

            if (_wave == WaveCount && _flying.Count == 0)
                EndCast();
        }

        private void UpdateFlash()
        {
            if (!leftFire.enabled && !rightFire.enabled)
                return;

            float progress = _wave == 0 ? 0f : (Time.time - _flashStart) / FlashDuration;
            if (progress >= 1f)
            {
                leftFire.enabled = rightFire.enabled = false;
                return;
            }

            float size = _wave == 0 ? 0.55f : Mathf.Lerp(1.05f, 0.35f, progress);
            leftFire.transform.localScale = rightFire.transform.localScale = Vector3.one * size;
            leftFire.color = rightFire.color = new Color(1f, 1f, 1f, 1f - progress);
        }

        private IcathianMissileJJW RentMissile()
        {
            if (_localPool == null)
            {
                var item = _pool?.Pop(missileItem);
                if (item is IcathianMissileJJW missile)
                    return missile;

                if (item != null)
                {
                    _pool.Push(item);
                    return null;
                }

                _poolRoot = new GameObject("MagicMissile Pool");
                if (_poolRoot.scene != gameObject.scene)
                    SceneManager.MoveGameObjectToScene(_poolRoot, gameObject.scene);
                var prefab = missileItem.prefab.GetComponent<IcathianMissileJJW>();
                _localPool = new Pool(prefab, _poolRoot.transform, missileItem.count);
            }

            var shot = (IcathianMissileJJW)_localPool.Pop();
            shot.ResetItem();
            return shot;
        }

        private void ReturnMissile(IcathianMissileJJW missile)
        {
            if (missile == null)
                return;

            if (_localPool != null)
                _localPool.Push(missile);
            else if (_pool as Object != null)
                _pool.Push(missile);
        }

        private bool LaunchWave()
        {
            bool launched = false;
            for (int i = 0; i < _targets.Length; i++)
            {
                var target = _targets[i];
                if (!target.IsAlive)
                    continue;

                var missile = RentMissile();
                if (missile == null)
                    return false;

                bool left = (i + _wave) % 2 == 0;
                SpriteRenderer muzzle = left ? leftFire : rightFire;
                muzzle.enabled = true;
                Transform origin = muzzle.transform;
                Vector2 outward = left ? -origin.up : origin.up;
                int slots = (_targets.Length + 1 - i % 2) / 2;
                float fan = i / 2 - (slots - 1) * 0.5f;
                float reach = 2.1f + _wave * 0.45f;
                Vector2 spread = outward * reach + (Vector2)origin.right * (fan * 1.3f - 0.85f);
                missile.Launch(target, origin, spread, _wave == WaveCount - 1, muzzle.sharedMaterial, playFlyby: !launched);
                _flying.Add(missile);
                launched = true;
            }

            if (!launched) return false;
            _flashStart = Time.time;
            return true;
        }

        private void OnDisable()
        {
            EndCast();
            _caster = null;
        }

        private void OnDestroy()
        {
            if (_poolRoot != null)
                Destroy(_poolRoot);
        }

        private static void ResetFlash(SpriteRenderer muzzle)
        {
            if (muzzle == null)
                return;

            muzzle.enabled = false;
            muzzle.color = Color.white;
            muzzle.transform.localScale = Vector3.one;
        }

        private void ClearTargets()
        {
            guides.Clear();
            if (_targets == null)
                return;

            ResetFlash(leftFire);
            ResetFlash(rightFire);
            foreach (var target in _targets)
                target.StopTracking();
            _targets = null;
            _combo = null;
        }

        private void EndCast()
        {
            _targetDeadline = 0f;
            ClearTargets();

            foreach (var missile in _flying)
                ReturnMissile(missile);
            _flying.Clear();
        }
    }
}
