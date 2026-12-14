using System.Collections.Generic;
using _Members.JJW._01.Code;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using UnityEngine;
using _TevLib.FeedbackSystem.Feedbacks;

public class EzrealAttack : MonoBehaviour
{
    [SerializeField]private BoxOverlap attackOverlap;
    [SerializeField] private float damage;
    [SerializeField] private SoundFeedback impactSound;
    private ComboStatApplier _comboStatApplier;
    private SandevistanAbility _sandevistan;

    private readonly HashSet<Collider2D> _hitColliders = new();

    public void SetComboStatApplier(ComboStatApplier comboStatApplier, SandevistanAbility sandevistan = null)
    {
        _comboStatApplier = comboStatApplier;
        _sandevistan = sandevistan;
    }

    private void OnEnable()
    {
        _hitColliders.Clear();
    }

    private void Update()
    {
        if (_sandevistan != null && _sandevistan.IsActive) return;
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
                if (_hitColliders.Count == 1 && impactSound != null) impactSound.PlayFeedback();
                if (_comboStatApplier != null)
                    _comboStatApplier.ApplyCombo(damageData);
            }
        }
    }
}
