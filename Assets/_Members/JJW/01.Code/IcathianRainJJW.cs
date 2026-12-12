using System.Collections.Generic;
using _Members.KJY._01.Scripts.Player;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        private const int WaveCount = 3;
        private const float FlashDuration = 0.065f;
        private float _flashStart;
        private readonly List<IcathianMissileJJW> _flying = new(30);
        private PlayerController _caster;
        private ComboStatApplier _combo;
        private IPoolingService _pool;
        private Pool _localPool;
        private GameObject _poolRoot;
        private MissileTarget[] _targets;
        private int _wave;
        private float _nextWaveTime;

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

        // MagicMissile의 MMF Player가 X를 누른 프레임에 호출한다.
        public void TryCast()
        {
            if (!isActiveAndEnabled || _targets != null || _caster == null || _caster.IsDead)
                return;

            detector.OnDetectEnemy();
            if (detector.Selected.Length == 0)
                return;

            if (_poolRoot == null)
            {
                _localPool = null;
                _pool = ServiceLocator.GetService<IPoolingService>();
            }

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

        // PlayerController.Update에서 보간된 조준 각도를 양쪽 발사대에 반영한다.
        private void LateUpdate()
        {
            if (_caster == null || _caster.IsDead)
            {
                if (_targets != null)
                    EndCast();
                return;
            }

            FollowAim();
            if (_targets == null)
                return;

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
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                var missile = _flying[i];
                if (missile.Advance(damagePerMissile, _combo))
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
                // 공용 풀에 등록된 씬은 기존 풀을 사용한다.
                var item = _pool?.Pop(missileItem);
                if (item is IcathianMissileJJW missile)
                    return missile;

                if (item != null)
                {
                    _pool.Push(item);
                    Debug.LogError("미사일 풀에 다른 프리팹이 등록되어 있습니다.", this);
                    return null;
                }

                // 미등록 씬에서도 같은 TevLib 풀을 쓴다. 발사체는 플레이어와 독립적으로 이동한다.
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
                // 같은 어깨에서 나가는 탄을 앞뒤로 나눠 첫 궤적이 겹치지 않게 한다.
                int slots = (_targets.Length + 1 - i % 2) / 2;
                float fan = i / 2 - (slots - 1) * 0.5f;
                float reach = 2.1f + _wave * 0.45f;
                Vector2 spread = outward * reach + (Vector2)origin.right * (fan * 1.3f - 0.85f);
                missile.Launch(target, origin, spread, _wave == WaveCount - 1);
                _flying.Add(missile);
            }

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

        private void EndCast()
        {
            if (_targets == null)
                return;

            ResetFlash(leftFire);
            ResetFlash(rightFire);
            foreach (var target in _targets)
                target.StopTracking();
            _targets = null;
            _combo = null;

            foreach (var missile in _flying)
                ReturnMissile(missile);
            _flying.Clear();
        }
    }
}
