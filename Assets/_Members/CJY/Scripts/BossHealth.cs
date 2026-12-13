using System;
using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat;
using TMPro;
using UnityEngine;
using AgentDamageable = _Members.KJY._01.Scripts.Agent.Combat.IDamageable;

namespace _Members.CJY.Scripts
{
    public class BossHealth : MonoBehaviour, IDamageable, AgentDamageable
    {
        [SerializeField] private TextMeshProUGUI bossHpText;
        [SerializeField] private float hitInvincibleTime = 0.05f; 

        public int MaxHp { get; private set; }
        public int CurHp { get; private set; } 
        public bool IsDead { get; private set; }
        
        public event Action<int> OnHealthChanged; 
        public event Action<int> OnHit;   
        public event Action OnDead;
        public event Action<DamageData> OnDamage;

        public AbstractAgent OwnerAgent => null;

        private float _lastHitTime;

        public void Init(int maxHp)
        {
            MaxHp = maxHp;
            CurHp = maxHp;
            IsDead = false;
            _lastHitTime = float.NegativeInfinity;
            
            NotifyHealth();
        }

        private void NotifyHealth()
        {
            if (bossHpText != null)
                bossHpText.text = $"{CurHp}/{MaxHp}";

            OnHealthChanged?.Invoke(CurHp);
        }

        public void TakeDamage(int damage)
        {
            if (IsDead || damage <= 0) return;
            if (Time.time < _lastHitTime + hitInvincibleTime) return;

            _lastHitTime = Time.time;
            CurHp = Mathf.Max(CurHp - damage, 0);

            OnHit?.Invoke(damage);
            NotifyHealth();

            if (CurHp <= 0)
            {
                IsDead = true;
                OnDead?.Invoke();
            }
        }

        public void ApplyDamage(DamageData damageData)
        {
            if (IsDead) return;

            OnDamage?.Invoke(damageData);
            TakeDamage(Mathf.CeilToInt(damageData.Damage));
        }

        public void Heal(int heal)
        {
            if (IsDead || heal <= 0) return;

            CurHp = Mathf.Min(CurHp + heal, MaxHp);
            NotifyHealth();
        }

        [ContextMenu("체력 -50")]
        private void TakeDamage50()
        {
            TakeDamage(50);
        }
    }
}