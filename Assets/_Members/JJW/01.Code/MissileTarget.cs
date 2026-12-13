using _Members.CJY.Scripts;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    internal sealed class MissileTarget
    {
        private readonly AbstractAgent _agent;
        private readonly BossHealth _boss;
        private readonly Collider2D _collider;
        private bool _died;

        public Transform Root { get; }
        public Vector2 Center => _collider.bounds.center;
        public Vector2 Extents => _collider.bounds.extents;
        public bool IsAlive
        {
            get
            {
                if (_died || _collider == null || !_collider.enabled || !_collider.gameObject.activeInHierarchy)
                    return false;

                if (_agent != null)
                    return !_agent.IsDead && _agent.HealthCompo != null && !_agent.HealthCompo.IsDead;

                return _boss != null && !_boss.IsDead && _boss.CurHp > 0;
            }
        }

        public MissileTarget(AbstractAgent agent)
        {
            _agent = agent;
            Root = agent.transform;
            _collider = agent.HitBox != null ? agent.HitBox.HitboxCollider : null;
        }

        public MissileTarget(BossHealth boss, Collider2D collider)
        {
            _boss = boss;
            Root = boss.transform;
            _collider = collider;
        }

        // 같은 오브젝트가 풀에서 부활해도 이전 시전의 표적으로 다시 잡지 않는다.
        public void TrackDeath()
        {
            if (_agent != null)
                _agent.HealthCompo.OnDead += MarkDead;
            else
                _boss.OnDead += MarkDead;
        }

        private void MarkDead()
        {
            _died = true;
        }

        public void StopTracking()
        {
            if (_agent != null && _agent.HealthCompo != null)
                _agent.HealthCompo.OnDead -= MarkDead;
            if (_boss != null)
                _boss.OnDead -= MarkDead;
        }

        public bool TryHit(float damage, Vector2 direction, ComboStatApplier combo,
            SandevistanAbility sandevistan = null)
        {
            // 콤보는 적중 시점에만 쌓고, 적의 HP와 피격 이벤트만 종료 시점으로 미룬다.
            if (sandevistan != null && sandevistan.IsActive)
            {
                if (!IsAlive) return false;
                sandevistan.StoreHit(this, _boss != null ? Mathf.CeilToInt(damage) : damage, direction);
                if (combo != null)
                {
                    if (_agent != null) combo.ApplyCombo(new DamageData(damage, direction, _agent.HitBox));
                    else combo.ApplyCombo();
                }
                return true;
            }

            if (_agent != null)
            {
                float before = _agent.HealthCompo.CurrentHealth;
                var data = new DamageData(damage, direction, _agent.HitBox);
                _agent.HitBox.ApplyDamage(data);
                if (_agent.HealthCompo.CurrentHealth >= before)
                    return false;

                if (combo != null)
                    combo.ApplyCombo(data);
                return true;
            }

            int previousHp = _boss.CurHp;
            _boss.TakeDamage(Mathf.CeilToInt(damage));
            if (_boss.CurHp >= previousHp)
                return false;

            if (combo != null)
                combo.ApplyCombo();
            return true;
        }
    }
}
