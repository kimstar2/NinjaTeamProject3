/*
using System;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using UnityEngine;
using IDamageable = _Members.CJY.Scripts.IDamageable;

public class EzrealAttack : MonoBehaviour
{
    [SerializeField]private BoxOverlap attackOverlap;
    [SerializeField] private float damage;
    private ComboStatApplier _comboStatApplier;

    private void Awake()
    {
        _comboStatApplier = owner.GetModule<ComboStatApplier>();
    }

    private void OnEzralAttack()
    {
        attackOverlap.Detect();

        for (int i = 0; i < attackOverlap.Count; i++)
        {
            if (attackOverlap.Result[i].TryGetComponent(out IDamageable damageable))
            {
                DamageData damageData = new DamageData(damage, Vector2.zero);
                damageable.ApplyDamage(damageData);
                _comboStatApplier.ApplyCombo(damageData);
            }
        }
    }
   
}
*/
