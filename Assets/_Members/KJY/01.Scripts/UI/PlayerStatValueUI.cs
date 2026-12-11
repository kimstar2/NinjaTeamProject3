using _Members.KJY._01.Scripts.Mono;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.UI
{
    public class PlayerStatValueUI : MonoBehaviour
    {
        [SerializeField] private bool useF2;
        [SerializeField] private MonoTMP statValueTMP;
        [SerializeField] private AgentStats targetStat;
        [SerializeField] private StatType statType;
        [SerializeField] private UnityEvent onValueChanged;
        [SerializeField] private MMF_Player increaseFeedback;
        private StatUnit _statUnit;
        private float _previousValue;

        private void Start()
        {
            if (!targetStat.TryGetStat(statType, out var stat)) return;
            _statUnit = stat;
            _previousValue = stat.Value;
            statValueTMP.SetText($"{_previousValue}");
            _statUnit.OnValueChanged += HandleStatValueChanged;
        }

        private void OnDestroy()
        {
            if (_statUnit != null)
                _statUnit.OnValueChanged -= HandleStatValueChanged;
        }

        private void HandleStatValueChanged()
        {
            float value = _statUnit.Value;
            bool increased = value > _previousValue;
            _previousValue = value;
            statValueTMP.SetText(useF2 ? $"{value:F2}" : $"{value}");
            if (increased && isActiveAndEnabled && increaseFeedback != null)
            {
                if (increaseFeedback.IsPlaying)
                    increaseFeedback.StopFeedbacks();

                increaseFeedback.PlayFeedbacks();
            }
            onValueChanged?.Invoke();
        }
    }
}
