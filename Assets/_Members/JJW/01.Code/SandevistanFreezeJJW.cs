using System.Collections.Generic;
using _Members.CJY.Scripts;
using _Members.KJY._01.Scripts.Agent;
using _Members.NKY.Scripts.Enemy;
using _Members.PJH._01.Script;
using _Members.PJH._01.Script.Skill;
using Unity.Behavior;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    internal sealed class SandevistanFreezeJJW
    {
        private const float WorldSize = 1_000_000f;
        private readonly Dictionary<GameObject, FrozenUnit> _units = new();
        private readonly List<GameObject> _removed = new();
        private readonly List<Collider2D> _colliders = new();
        private readonly HashSet<SkillDataSO> _skills = new();
        private ContactFilter2D _filter;

        public void Begin()
        {
            _filter = new ContactFilter2D { useTriggers = true };
            _filter.SetLayerMask(LayerMask.GetMask("Enemy", "Boss"));

            foreach (var graph in Object.FindObjectsByType<BehaviorGraphAgent>(FindObjectsSortMode.None))
                TryFreeze(graph.gameObject);
            FindNewUnits();

            if (_skills.Count == 0) return;
            foreach (var cast in Object.FindObjectsByType<AbstractSkill>(FindObjectsSortMode.None))
            {
                if (!_skills.Contains(cast.SkillData)) continue;
                var warning = cast.GetComponentInChildren<RangeWarning>();
                if (cast is ProjectileSkill && warning == null) continue;
                if (warning != null) warning.SetActiveFalse();
                if (cast is AreaSkill)
                    cast.SendMessage("StopDamage", SendMessageOptions.DontRequireReceiver);
                cast.EndSkillAnimation();
                cast.EndDestroy();
            }
        }

        public void Tick()
        {
            foreach (var pair in _units)
            {
                if (pair.Key == null || !pair.Key.activeInHierarchy || pair.Value.BossDied)
                {
                    pair.Value.Release();
                    _removed.Add(pair.Key);
                }
                else
                    pair.Value.StopActions();
            }
            foreach (var key in _removed) _units.Remove(key);
            _removed.Clear();

            FindNewUnits();
        }

        private void FindNewUnits()
        {
            Physics2D.OverlapBox(Vector2.zero, Vector2.one * WorldSize, 0f, _filter, _colliders);
            foreach (var collider in _colliders)
            {
                var body = collider.attachedRigidbody;
                TryFreeze(body != null ? body.gameObject : collider.gameObject);
            }
        }

        private void TryFreeze(GameObject root)
        {
            if (_units.ContainsKey(root) || !root.activeInHierarchy) return;
            if ((_filter.layerMask & (1 << root.layer)) == 0) return;

            if (root.TryGetComponent<AbstractEnemy>(out var enemy) && enemy.IsDead) return;
            var unit = new FrozenUnit(root);
            if (unit.BossDied) return;
            _units.Add(root, unit);
            unit.Freeze(_skills);
        }

        public void Release()
        {
            foreach (var unit in _units.Values) unit.Release();
            _units.Clear();
            _colliders.Clear();
            _skills.Clear();
        }

        private sealed class FrozenUnit
        {
            private readonly Rigidbody2D _body;
            private readonly RigidbodyConstraints2D _constraints;
            private readonly BehaviorGraphAgent _graph;
            private readonly Boss _boss;
            private readonly AbstractAgent _agent;
            private readonly List<Behaviour> _paused = new();
            private readonly Animator _animator;
            private readonly float _speed;
            private bool _resumeGraph;

            public bool BossDied => _boss != null && _boss.IsDead;

            public FrozenUnit(GameObject root)
            {
                _body = root.GetComponent<Rigidbody2D>();
                if (_body != null) _constraints = _body.constraints;
                _graph = root.GetComponent<BehaviorGraphAgent>();
                _boss = root.GetComponent<Boss>();
                _agent = root.GetComponent<AbstractAgent>();
                _animator = root.GetComponentInChildren<Animator>();
                if (_animator != null) _speed = _animator.speed;
            }

            public void Freeze(HashSet<SkillDataSO> skills)
            {
                StopActions();
                Pause(_agent);
                if (_agent is AbstractEnemy enemy)
                {
                    if (enemy.WeaponCompo != null && enemy.WeaponCompo.CurrentWeapon is IAsyncWeapon weapon)
                        weapon.CancelToken();
                    Pause(enemy.MoveCompo);
                    if (enemy.SkillCompo != null && enemy.SkillCompo.SkillData != null)
                        skills.Add(enemy.SkillCompo.SkillData);
                }
                if (_boss != null)
                {
                    _boss.MoveCompo.StopMove();
                    Pause(_boss.MoveCompo);
                }

                if (_body != null)
                {
                    _body.linearVelocity = Vector2.zero;
                    _body.angularVelocity = 0f;
                    _body.constraints = RigidbodyConstraints2D.FreezeAll;
                }
                if (_animator != null) _animator.speed = 0f;
            }

            public void StopActions()
            {
                if (_graph != null && _graph.enabled)
                {
                    _resumeGraph = true;
                    _graph.enabled = false;
                    if (_graph.Graph != null) _graph.Restart();
                }
                if (_boss != null)
                {
                    if (_boss.IsPatternPlaying) _boss.StopPattern();
                    if (_boss.didStart) Pause(_boss);
                }
            }

            private void Pause(Behaviour behaviour)
            {
                if (behaviour == null || !behaviour.enabled) return;
                _paused.Add(behaviour);
                behaviour.enabled = false;
            }

            public void Release()
            {
                if (_body != null) _body.constraints = _constraints;
                if (_animator != null) _animator.speed = _speed;
                foreach (var behaviour in _paused)
                    if (behaviour != null) behaviour.enabled = true;

                if (_resumeGraph && _graph != null && !BossDied)
                    _graph.enabled = true;
            }
        }
    }
}
