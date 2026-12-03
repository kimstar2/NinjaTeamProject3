using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using NaughtyAttributes;
using UnityEditor.Rendering;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Stat
{
    [Serializable]
    public class StatUnit
    {
        public float BaseValue;
        [SerializeField] protected float _value;

        public virtual float Value
        {
            get
            {
                if (IsDirty || !Mathf.Approximately(BaseValue, LastBaseValue)) // 변경 요청 혹은 베이스 밸류가 다를때
                {
                    LastBaseValue = BaseValue;
                    _value = CalculateFinalValue();
                    IsDirty = false;
                }
                return _value; 
            }
        }
        
        protected bool IsDirty = true;
        protected float LastBaseValue = float.MinValue;

        protected readonly List<StatModifier> statModifiers;
        public ReadOnlyCollection<StatModifier> StatModifiers;

        public StatUnit()
        {
            statModifiers = new List<StatModifier>();
            StatModifiers = statModifiers.AsReadOnly();
        }

        // 이런게 있엇네
        public StatUnit(float baseValue) : this() // 기본생성자 호출
        {
            BaseValue = baseValue;
        }
        
        public virtual void AddModifier(StatModifier mod)
        {
            IsDirty = true;
            statModifiers.Add(mod);
            statModifiers.Sort(CompareModifierOrder);
        }

        public virtual bool RemoveModifier(StatModifier mod)
        {
            if (statModifiers.Remove(mod))
            {
                IsDirty = true;
                return true;
            }
            return false;
        }

        public virtual bool RemoveAllModifiersFromSource(object source)
        {
            bool didRemove = false;

            for (int i = statModifiers.Count - 1; i >= 0; i--)
            {
                if (statModifiers[i].Source == source)
                {
                    IsDirty = true;
                    didRemove = true;
                    statModifiers.RemoveAt(i);
                }
            }

            return didRemove;
        }

        protected virtual int CompareModifierOrder(StatModifier mod1, StatModifier mod2)
        {
            return mod1.Order < mod2.Order ? -1 : mod1.Order > mod2.Order ? 1 : 0;
        }

        protected virtual float CalculateFinalValue()
        {
            Debug.Log("calc");
            float finalValue = BaseValue;
            float sumPercentAdd = 0;

            for (int i = 0; i < statModifiers.Count; i++)
            {
                StatModifier mod = statModifiers[i];

                switch (mod.Type)
                {
                    case StatModType.Flat:
                        finalValue += mod.Value;
                        break;
                    case StatModType.PercentAdd:
                        sumPercentAdd += mod.Value;

                        if (i + 1 < statModifiers.Count || statModifiers[i + 1].Type != StatModType.PercentAdd)
                        {
                            finalValue *= 1 + sumPercentAdd;
                            sumPercentAdd = 0;
                        }
                        break;
                    case StatModType.PercentMulti:
                        finalValue *= 1 + mod.Value;
                        break;
                }
            }
            return Mathf.Round(finalValue);
        }
    }
}