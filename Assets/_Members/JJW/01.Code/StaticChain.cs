using System.Collections.Generic;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon.Dagger;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon.Razer;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Player;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;
using _TevLib.FeedbackSystem.Feedbacks;
using BossHealth = _Members.CJY.Scripts.BossHealth;

namespace _Members.JJW._01.Code
{
    public sealed class StaticChain : PlayerSkills
    {
        [SerializeField, Min(0.1f)] private float duration = 6f;

        [Header("스태틱 추가 피해 (대상당)")]
        [Tooltip("평타 피해와 별개로 첫 대상과 번개가 튕긴 각 대상에게 한 번씩 주는 피해입니다.")]
        [SerializeField, Min(1)] private int bonusDamage = 10;

        [Header("연쇄 번개 (첫 적 포함)")]
        [SerializeField, Min(1)]
        [Tooltip("1이면 처음 맞은 적만, 5이면 처음 맞은 적과 주변 적 최대 4명에게 번개가 적중합니다.")]
        private int maxTargets = 5;
        [SerializeField, Min(0.1f)] private float jumpRadius = 5f;
        [SerializeField] private CircleOverlap jumpArea;
        [SerializeField] private PoolItemSO arcItem;
        [SerializeField] private SoundFeedback arcSound;

        private readonly HashSet<Transform> _visited = new();
        private readonly List<Collider2D> _overflow = new();
        private readonly List<StaticArcFX> _effects = new();
        private Pool _pool;
        private PlayerController _player;
        private AgentWeaponHandler _handler;
        private AbstractWeapon _weapon;
        private BaseOverlap _weaponArea;
        private AbstractAgent _daggerHit;
        private double _expires;

        public bool IsActive => _handler != null && _player != null && !_player.IsDead
            && Time.timeAsDouble < _expires;

        public override bool CanReturnToPool => _handler == null && _effects.Count == 0;

        private void Awake()
        {
            _pool = new Pool(arcItem.prefab.GetComponent<StaticArcFX>(), transform, arcItem.count);
        }

        protected override void OnUseSkill()
        {
            if (IsActive) return;

            StopBuff();
            _player = GetComponentInParent<PlayerController>();
            if (_player == null || _player.IsDead || _player.WeaponHandler == null) return;

            _expires = Time.timeAsDouble + duration;
            _handler = _player.WeaponHandler;
            _handler.OnWeaponChanged += BindWeapon;
            BindWeapon(null);
        }

        private void BindWeapon(WeaponDataSO data)
        {
            UnbindWeapon();
            _weapon = _handler.CurrentWeapon;
            if (_weapon == null) return;

            _weapon.OnAttackSuccess += OnHit;
            _weaponArea = _weapon switch
            {
                WeaponDagger => _weapon.GetComponentInChildren<CircleOverlap>(true),
                WeaponRazer => _weapon.GetComponentInChildren<BoxOverlap>(true),
                _ => null
            };
        }

        private void UnbindWeapon()
        {
            if (_weapon != null)
                _weapon.OnAttackSuccess -= OnHit;
            _weapon = null;
            _weaponArea = null;
        }

        private void OnHit(DamageData data)
        {
            if (!IsActive) return;

            // 단검은 피해 정보 갱신 전에, 레이저는 마지막 대상만 담아 이벤트를 보낸다.
            // 범위 평타는 해당 공격이 실제로 처리한 첫 번째 적부터 시작한다.
            if (_daggerHit != null) return;
            var first = FirstHit();
            if (first == null && _weapon is not WeaponDagger) first = data.Target?.OwnerAgent;
            if (first == null || first == _player) return;

            // 단검은 대상마다 이벤트가 오므로 한 번만 예약하고 기본 피해가 끝난 뒤 발동한다.
            if (_weapon is WeaponDagger) _daggerHit = first;
            else Discharge(first);
        }

        private AbstractAgent FirstHit()
        {
            if (_weaponArea == null) return null;
            for (int i = 0; i < _weaponArea.Count; i++)
            {
                var collider = _weaponArea.Result[i];
                if (collider == null || !collider.TryGetComponent<IDamageable>(out var hit)) continue;
                if (hit.OwnerAgent != null && hit.OwnerAgent != _player) return hit.OwnerAgent;
            }
            return null;
        }

        private void Discharge(AbstractAgent first)
        {
            _visited.Clear();
            _visited.Add(_player.transform);
            var sandevistan = _player.GetComponent<SandevistanAbility>();
            var target = new MissileTarget(first);
            Vector2 from = _player.transform.position;

            for (int hop = 0; hop < maxTargets && target != null; hop++)
            {
                _visited.Add(target.Root);
                // 평타로 처치된 적도 마지막 위치에서 다음 적에게 번개를 전달한다.
                Vector2 to = target.IsAlive ? target.Center : (Vector2)target.Root.position;
                if (target.IsAlive)
                    target.TryHit(bonusDamage, (to - from).normalized, null, sandevistan);

                if (hop == 0 && arcSound != null) arcSound.PlayFeedback();
                var arc = (StaticArcFX)_pool.Pop();
                arc.Play(from, to, hop);
                _effects.Add(arc);
                from = to;
                if (hop + 1 < maxTargets) target = FindNext(to);
            }
        }

        private MissileTarget FindNext(Vector2 center)
        {
            jumpArea.TargetTransform.position = center;
            jumpArea.SetRadius(jumpRadius);
            jumpArea.Detect();
            IReadOnlyList<Collider2D> hits = jumpArea.Result;
            int count = jumpArea.Count;
            if (count == jumpArea.Result.Length)
            {
                count = Physics2D.OverlapCircle(center, jumpRadius, jumpArea.ContactFilter, _overflow);
                hits = _overflow;
            }

            float nearest = jumpRadius * jumpRadius;
            MissileTarget best = null;
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = hits[i];
                var agent = hit.GetComponentInParent<AbstractAgent>();
                MissileTarget candidate;
                if (agent != null)
                {
                    if (_visited.Contains(agent.transform)) continue;
                    candidate = new MissileTarget(agent);
                }
                else
                {
                    var boss = hit.GetComponentInParent<BossHealth>();
                    if (boss == null || _visited.Contains(boss.transform)) continue;
                    candidate = new MissileTarget(boss, hit);
                }

                if (!candidate.IsAlive) continue;
                float distance = (candidate.Center - center).sqrMagnitude;
                if (distance > nearest) continue;
                nearest = distance;
                best = candidate;
            }
            return best;
        }

        private void LateUpdate()
        {
            if (_weapon != null || _handler != null)
            {
                if (!IsActive) StopBuff();
                else if (_daggerHit != null)
                {
                    Discharge(_daggerHit);
                    _daggerHit = null;
                }
            }

            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                if (_effects[i].Tick()) continue;
                _pool.Push(_effects[i]);
                _effects.RemoveAt(i);
            }
        }

        private void StopBuff()
        {
            UnbindWeapon();
            if (_handler != null) _handler.OnWeaponChanged -= BindWeapon;
            _handler = null;
            _player = null;
            _daggerHit = null;
        }

        private void OnDisable() => Unequip();

        private void OnTransformParentChanged()
        {
            if (!Application.isPlaying) return;
            Unequip();
            if (transform.parent != null) transform.localPosition = Vector3.zero;
        }

        private void Unequip()
        {
            StopBuff();
            foreach (var effect in _effects)
                if (effect != null) _pool.Push(effect);
            _effects.Clear();
        }
    }
}
