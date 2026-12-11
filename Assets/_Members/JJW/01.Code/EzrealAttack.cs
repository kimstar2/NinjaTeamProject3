using System.Collections.Generic;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using UnityEngine;

public class EzrealAttack : MonoBehaviour
{
    [SerializeField]private BoxOverlap attackOverlap;
    [SerializeField] private float damage;
    private ComboStatApplier _comboStatApplier;

    private readonly HashSet<Collider2D> _hitColliders = new();

    public void SetComboStatApplier(ComboStatApplier comboStatApplier)
    {
        _comboStatApplier = comboStatApplier;
    }

    private void OnEnable()
    {
        _hitColliders.Clear();
    }

    private void Update()
    {
        OnEzralAttack();
    }


    private void OnEzralAttack()
    {
        attackOverlap.Detect();

        for (int i = 0; i < attackOverlap.Count; i++)
        {
            if (attackOverlap.Result[i].TryGetComponent(out IDamageable damageable))
            {
                if (!_hitColliders.Add(attackOverlap.Result[i])) continue;
                Vector2 dir  = (attackOverlap.Result[i].transform.position - transform.position).normalized;    
                DamageData damageData = new DamageData(damage, dir, damageable);
                damageable.ApplyDamage(damageData);
                if (_comboStatApplier != null)
                    _comboStatApplier.ApplyCombo(damageData);
            }
        }
    }
}

