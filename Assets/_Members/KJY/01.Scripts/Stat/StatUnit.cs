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
        public bool useDebug;
        public float baseValue;
        public float minValue;
        public float maxValue;
        
        protected float _value;
        
        public virtual float Value
        {
            get
            {
                if (IsDirty || !Mathf.Approximately(baseValue, LastBaseValue)) // 변경 요청 혹은 베이스 밸류가 다를때
                {
                    LastBaseValue = baseValue;
                    _value = Mathf.Clamp(CalculateFinalValue(),minValue, maxValue);
                    IsDirty = false;
                }
                return _value; 
            }
        }
        
        protected bool IsDirty = true;
        protected float LastBaseValue = float.MinValue;

        protected readonly List<StatModifier> statModifiers;
        public ReadOnlyCollection<StatModifier> StatModifiers;
        public event Action OnValueChanged;

        public StatUnit()
        {
            statModifiers = new List<StatModifier>();
            StatModifiers = statModifiers.AsReadOnly();
        }

        // 이런게 있엇네
        public StatUnit(float baseValue) : this() // 기본생성자 호출
        {
            this.baseValue = baseValue;
            maxValue = float.MaxValue;
        }
        
        public virtual void AddModifier(StatModifier mod)
        {
            IsDirty = true;
            statModifiers.Add(mod);
            statModifiers.Sort(CompareModifierOrder);
            OnValueChanged?.Invoke();
        }

        public virtual bool RemoveModifier(StatModifier mod)
        {
            if (statModifiers.Remove(mod))
            {
                IsDirty = true;
                OnValueChanged?.Invoke();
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
                    OnValueChanged?.Invoke();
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
            float finalValue = baseValue;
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

                        if (i + 1 >= statModifiers.Count || statModifiers[i + 1].Type != StatModType.PercentAdd)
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
            return finalValue;
        }
    }
}
