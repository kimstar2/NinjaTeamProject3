using _Members.KJY._01.Scripts.Mono;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.UI
{
    public class PlayerStatValueUI : MonoBehaviour
    {
        [SerializeField] private MonoTMP statValueTMP;
        [SerializeField] private AgentStats targetStat;
        [SerializeField] private StatType statType;
        [SerializeField] private UnityEvent onValueChanged;
        private StatUnit _statUnit;

        private void Start()
        {
            if (!targetStat.TryGetStat(statType, out var stat)) return;
            Debug.Log("D");
            _statUnit = stat;
            _statUnit.OnValueChanged += HandleStatValueChanged;
        }

        private void OnDestroy()
        {
            if (_statUnit != null)
                _statUnit.OnValueChanged -= HandleStatValueChanged;
        }

        private void HandleStatValueChanged()
        {
            statValueTMP.SetText($"{_statUnit.Value}");
            onValueChanged?.Invoke();
        }
    }
}