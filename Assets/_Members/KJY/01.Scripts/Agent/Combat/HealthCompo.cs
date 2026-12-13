using System;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using _TevLib.ModuleSystem;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.Agent.Combat
{
    public class HealthCompo : MonoModule
    {
        [SerializeField] private UnityEvent onHit;
        [SerializeField] private UnityEvent onDead;
        private AgentStats _agentStats;

        private StatUnit _maxHealth;
        private StatUnit _currentHealth;

        public float MaxHealth
        {
            get => _maxHealth.Value;
            private set
            {
                if (Mathf.Approximately(_maxHealth.Value, value)) return;
                _maxHealth.baseValue = Mathf.Max(0, value);
            }
        }

        public float CurrentHealth
        {
            get => _currentHealth.Value;
            private set
            {
                _currentHealth.baseValue = Mathf.Clamp(value, 0, MaxHealth);
                OnHealthChanged?.Invoke(_currentHealth.Value);
            }
        }

        public float GetHealthPer => CurrentHealth / MaxHealth;
        public bool IsDead => CurrentHealth <= 0;
        public event Action<float> OnHealthChanged;
        public event Action OnDead;
        public event Action<DamageData> OnHit;

        public override void Init(ModuleOwner owner)
        {
            base.Init(owner);
            _agentStats = owner.GetModule<AgentStats>();
        }

        public void Init()
        {
            if (!_agentStats.TryGetStat(StatType.MaxHealth, out _maxHealth) ||
                !_agentStats.TryGetStat(StatType.Health, out _currentHealth))
            {
                Debug.LogError("Module로 AgentStat 장착 및 MaxHealth, Health 세팅을 해주세요.");
                return;
            }

            CurrentHealth = MaxHealth;
        }

        public void TakeDamage(float damage)
        {
            if (IsDead) return;
            CurrentHealth -= damage;
            onHit?.Invoke();
            OnHit?.Invoke(new DamageData(damage, Vector2.zero));
            if (IsDead)
            {
                OnDead?.Invoke();
                onDead?.Invoke();
            }
        }

        public void TakeDamage(DamageData damageData)
        {
            if (IsDead) return;
            CurrentHealth -= damageData.Damage;
            onHit?.Invoke();
            OnHit?.Invoke(damageData);
            if (IsDead)
            {
                OnDead?.Invoke();
                onDead?.Invoke();
            }
        }

        public void TakeHeal(float heal)
        {
            if (IsDead) return;
            CurrentHealth += heal;
        }
    }
}