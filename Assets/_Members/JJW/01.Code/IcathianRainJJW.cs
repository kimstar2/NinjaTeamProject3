using System.Collections.Generic;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    public sealed class IcathianRainJJW : MonoBehaviour
    {
        [SerializeField] private DetectEnemy detector;
        [SerializeField] private SpriteRenderer leftFire;
        [SerializeField] private SpriteRenderer rightFire;
        [SerializeField] private PoolItemSO missileItem;
        [SerializeField, Min(1)] private int damagePerMissile = 10;
        [SerializeField, Min(0f)] private float chargeTime = 0.06f;
        [SerializeField, Min(0.01f)] private float waveInterval = 0.08f;

        [Header("Sound")]
        [SerializeField] private AudioClip launchSound;
        [SerializeField] private AudioClip hitSound;
        [SerializeField, Range(0f, 1f)] private float soundVolume = 0.55f;

        private const int WaveCount = 3;
        private const float FlashDuration = 0.065f;
        private AudioSource _audio;
        private float _flashStart;
        private readonly List<IcathianMissileJJW> _flying = new(30);
        private AbstractAgent _caster;
        private ComboStatApplier _combo;
        private IPoolingService _pool;
        private MissileTarget[] _targets;
        private int _wave;
        private float _nextWaveTime;

        private void Awake()
        {
            _caster = GetComponentInParent<AbstractAgent>();
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.playOnAwake = false;
            _audio.spatialBlend = 0f;
        }

        // MagicMissile의 MMF Player가 X를 누른 프레임에 호출한다.
        public void TryCast()
        {
            if (!isActiveAndEnabled || _targets != null || _caster == null || _caster.IsDead)
                return;

            detector.OnDetectEnemy();
            if (detector.Selected.Length == 0)
                return;

            _pool = ServiceLocator.GetService<IPoolingService>();
            if (_pool == null)
                return;

            _combo = _caster.GetModule<ComboStatApplier>();
            _targets = detector.Selected;
            foreach (var target in _targets)
                target.TrackDeath();

            _wave = 0;
            _nextWaveTime = Time.time + chargeTime;
            _flashStart = Time.time;
            leftFire.color = rightFire.color = Color.white;
            leftFire.enabled = rightFire.enabled = true;
        }

        private void Update()
        {
            if (_targets == null)
                return;

            if (_caster == null || _caster.IsDead)
            {
                EndCast();
                return;
            }

            if (_wave < WaveCount && Time.time >= _nextWaveTime)
            {
                leftFire.enabled = rightFire.enabled = false;
                if (!LaunchWave())
                {
                    EndCast();
                    return;
                }

                _wave++;
                _nextWaveTime = Time.time + waveInterval;
            }

            UpdateFlash();
            bool waveHit = false;
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                var missile = _flying[i];
                bool active = missile.Advance(damagePerMissile, _combo, out bool landed);
                waveHit |= landed;
                if (active)
                    continue;

                _flying.RemoveAt(i);
                _pool.Push(missile);
            }

            // 한 차수에 여러 명이 맞아도 타격음은 한 번만 재생한다.
            if (waveHit && hitSound != null)
                _audio.PlayOneShot(hitSound, soundVolume);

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

        private bool LaunchWave()
        {
            for (int i = 0; i < _targets.Length; i++)
            {
                var target = _targets[i];
                if (!target.IsAlive)
                    continue;

                var item = _pool.Pop(missileItem);
                if (item is not IcathianMissileJJW missile)
                {
                    if (item != null)
                        _pool.Push(item);
                    Debug.LogError("미사일 프리팹과 PoolService의 등록 항목을 확인하세요.", this);
                    return false;
                }

                bool left = (i + _wave) % 2 == 0;
                SpriteRenderer muzzle = left ? leftFire : rightFire;
                muzzle.enabled = true;
                Transform origin = muzzle.transform;
                Vector2 outward = left ? -origin.up : origin.up;
                // 같은 어깨에서 나가는 탄을 앞뒤로 나눠 첫 궤적이 겹치지 않게 한다.
                int slots = (_targets.Length + 1 - i % 2) / 2;
                float fan = i / 2 - (slots - 1) * 0.5f;
                float reach = 2.1f + _wave * 0.45f;
                Vector2 spread = outward * reach + (Vector2)origin.right * (fan * 1.3f - 0.85f);
                missile.Launch(target, origin, spread, _wave == WaveCount - 1);
                _flying.Add(missile);
            }

            _flashStart = Time.time;
            if ((leftFire.enabled || rightFire.enabled) && launchSound != null)
                _audio.PlayOneShot(launchSound, soundVolume * 0.7f);
            return true;
        }

        private void OnDisable()
        {
            EndCast();
        }

        private static void ResetFlash(SpriteRenderer muzzle)
        {
            if (muzzle == null)
                return;

            muzzle.enabled = false;
            muzzle.color = Color.white;
            muzzle.transform.localScale = Vector3.one;
        }

        private void EndCast()
        {
            if (_targets == null)
                return;

            ResetFlash(leftFire);
            ResetFlash(rightFire);
            foreach (var target in _targets)
                target.StopTracking();
            _targets = null;

            foreach (var missile in _flying)
            {
                if (missile != null && _pool as Object != null)
                    _pool.Push(missile);
            }
            _flying.Clear();
        }
    }
}
