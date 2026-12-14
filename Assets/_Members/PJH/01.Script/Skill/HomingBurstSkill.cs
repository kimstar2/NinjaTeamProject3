using System.Collections.Generic;
using System.Threading;
using _Members.JJW._01.Code;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Player;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using _TevLib.ServiceLocatorSystem.AudioService;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Members.PJH._01.Script.Skill
{
    public class HomingBurstSkill : AbstractSkill
    {
        private const int ShotCount = 3;
        private static readonly Dictionary<Scene, Dictionary<PoolItemSO, Pool>> ScenePools = new();

        [SerializeField] private PoolItemSO missilePool;
        [SerializeField, Min(0f)] private float shotInterval = 0.25f;

        private readonly List<IcathianMissileJJW> _flying = new(ShotCount);
        private AbstractAgent _targetAgent;
        private MissileTarget _target;
        private IPoolingService _poolService;
        private Pool _localCastPool;
        private Pool _localMissilePool;
        private bool _launching;

        internal bool TrySetTarget(GameObject target)
        {
            if (target != null && target.TryGetComponent<PlayerController>(out var player))
            {
                _targetAgent = player;
                return true;
            }

            foreach (PlayerController candidate in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            {
                if (candidate.gameObject.scene != gameObject.scene)
                    continue;

                _targetAgent = candidate;
                return true;
            }

            return false;
        }

        internal void SetLocalCastPool(Pool pool)
        {
            _localCastPool = pool;
        }

        public override void UseSkill()
        {
            UseSkillAsync(destroyCancellationToken).Forget();
        }

        public override async UniTask UseSkillAsync(CancellationToken token)
        {
            if (_targetAgent == null || missilePool == null || missilePool.prefab == null)
            {
                EndDestroy();
                return;
            }

            if (!await CastAfterWarning(token))
                return;

            if (_targetAgent == null)
            {
                EndDestroy();
                return;
            }

            var target = new MissileTarget(_targetAgent);
            if (!target.IsAlive)
            {
                EndDestroy();
                return;
            }

            _poolService = ServiceLocator.GetService<IPoolingService>();
            _target = target;
            _target.TrackDeath();
            _launching = true;

            try
            {
                for (int shot = 0; shot < ShotCount; shot++)
                {
                    if (_target != target || token.IsCancellationRequested || !target.IsAlive)
                        break;

                    if (!LaunchMissile(target, shot))
                        break;

                    if (shot == ShotCount - 1 || shotInterval <= 0f)
                        continue;

                    bool canceled = await UniTask
                        .WaitForSeconds(shotInterval, cancellationToken: token)
                        .SuppressCancellationThrow();
                    if (canceled)
                        break;
                }
            }
            finally
            {
                if (_target == target)
                    _launching = false;
            }
        }

        private bool LaunchMissile(MissileTarget target, int shot)
        {
            IPoolable item;
            if (_localMissilePool != null)
            {
                item = _localMissilePool.Pop();
                item.ResetItem();
            }
            else
            {
                item = _poolService?.Pop(missilePool);
                item ??= RentLocal(missilePool, gameObject.scene, ShotCount, out _localMissilePool);
            }

            if (item is not IcathianMissileJJW missile)
            {
                if (item != null)
                {
                    if (_localMissilePool != null)
                        _localMissilePool.Push(item);
                    else
                        _poolService?.Push(item);
                }
                return false;
            }

            Vector2 direction = (target.Center - (Vector2)transform.position).normalized;
            if (direction == Vector2.zero)
                direction = Vector2.right;

            Vector2 spread = direction + Vector2.Perpendicular(direction) * (shot - 1);
            missile.Launch(target, transform, spread, finisher: shot == ShotCount - 1,
                impactGroup: SfxGroup.EnemyImpact);
            _flying.Add(missile);
            PlayActivationSound(shot);
            return true;
        }

        private void LateUpdate()
        {
            if (_target == null)
                return;

            int damage = Mathf.RoundToInt(SkillData.skillDamage);
            for (int i = _flying.Count - 1; i >= 0; i--)
            {
                IcathianMissileJJW missile = _flying[i];
                if (missile != null && missile.Advance(damage, combo: null))
                    continue;

                _flying.RemoveAt(i);
                ReturnMissile(missile);
            }

            if (!_launching && _flying.Count == 0)
                EndDestroy();
        }

        public override void EndDestroy()
        {
            if (_localCastPool != null)
                _localCastPool.Push(this);
            else
                base.EndDestroy();
        }

        private void ReturnMissile(IcathianMissileJJW missile)
        {
            if (missile == null)
                return;

            if (_localMissilePool != null)
                _localMissilePool.Push(missile);
            else if (_poolService is Object service && service != null)
                _poolService.Push(missile);
        }

        private void OnDisable()
        {
            _target?.StopTracking();
            _target = null;
            _targetAgent = null;
            _launching = false;

            foreach (IcathianMissileJJW missile in _flying)
                ReturnMissile(missile);

            _flying.Clear();
            _localCastPool = null;
            _localMissilePool = null;
            _poolService = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetScenePools()
        {
            ScenePools.Clear();
            SceneManager.sceneUnloaded -= RemoveScenePools;
            SceneManager.sceneUnloaded += RemoveScenePools;
        }

        private static void RemoveScenePools(Scene scene)
        {
            ScenePools.Remove(scene);
        }

        internal static IPoolable RentLocal(PoolItemSO item, Scene scene, int count, out Pool pool)
        {
            pool = null;
            if (!item.prefab.TryGetComponent<IPoolable>(out var prefab))
                return null;

            if (!ScenePools.TryGetValue(scene, out var pools))
            {
                pools = new Dictionary<PoolItemSO, Pool>();
                ScenePools.Add(scene, pools);
            }

            if (!pools.TryGetValue(item, out pool))
            {
                var root = new GameObject(item.itemName + " Pool");
                SceneManager.MoveGameObjectToScene(root, scene);
                pool = new Pool(prefab, root.transform, count);
                pools.Add(item, pool);
            }

            IPoolable instance = pool.Pop();
            instance.ResetItem();
            return instance;
        }
    }
}
