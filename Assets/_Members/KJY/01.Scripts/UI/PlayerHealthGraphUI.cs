using System;
using System.Collections.Generic;
using _Members.KJY._01.Scripts.Mono;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using Coffee.UIEffects;
using Coffee.UIEffects.Timeline;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using TMPro;
using UnityEngine;

namespace _Members.KJY._01.Scripts.UI
{
    public class PlayerHealthGraphUI : MonoBehaviour
    {
        [SerializeField] private AgentStats agentStats;
        [SerializeField] private bool onStartCheck;
        [SerializeField] private int maxColumn;
        
        [Header("Graph Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private LineRenderer graphLine;
        [SerializeField] private float checkingInterval;
        
        [Header("Text Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private UIEffect[] textUiEffects;
        [SerializeField] private Material damagedMaterial;
        [SerializeField] private Material healMaterial;
        [SerializeField] private MonoTMP valueTMP;
        [SerializeField] private MonoTMP healthPerTMP;
        
        private RectTransform _vitalRect;
        private bool _isChecking;
        
        public readonly Queue<float> GraphValues = new();
        public StatUnit HealthStat {get; private set;}
        public StatUnit MaxHealthStat {get; private set;}
        public float BeforeHealthValue {get; private set;}
        public float HalfHeight => _vitalRect.sizeDelta.y / 2f;

        private void Awake()
        {
            _vitalRect = transform as RectTransform;
        }

        private void Start()
        {
            if (agentStats.TryGetStat(StatType.Health, out var h) &&
                agentStats.TryGetStat(StatType.MaxHealth, out var maxH))
            {
                HealthStat = h;
                MaxHealthStat = maxH;
            }
            
            if (onStartCheck)
                EnableChecking();
        }
        
        public void EnableChecking()
        {
            _isChecking = true;
            CheckAsync().Forget();
        }
        
        public void DisableChecking()
        {
            _isChecking = false;
        }
        
        private async UniTask CheckAsync()
        {
            for (int i = 0 ; i < maxColumn ; i++)
                GraphValues.Enqueue(HalfHeight);
            while (_isChecking)
            {
                UpdateGraph();
                await UniTask.Delay(TimeSpan.FromSeconds(checkingInterval), cancellationToken: destroyCancellationToken);
            }
        }

        private void UpdateGraph()
        {
            if (GraphValues.Count > maxColumn)
                GraphValues.Dequeue();
            
            float diff = BeforeHealthValue - HealthStat.Value;
            GraphValues.Enqueue(-diff / MaxHealthStat.Value * HalfHeight + HalfHeight);
            graphLine.positionCount = GraphValues.Count;
            
            float[] graphArr = GraphValues.ToArray();
            for (int i = 0; i < GraphValues.Count; i++)
                graphLine.SetPosition(i,new Vector3(_vitalRect.sizeDelta.x/maxColumn * i, graphArr[i]));

            Material material = diff > 0 ? damagedMaterial : healMaterial;
            
            graphLine.material = material;
            valueTMP.SetText($"{-diff:F2}");
            healthPerTMP.SetText($"{(HealthStat.Value/HealthStat.maxValue*100):F1}%");

            foreach (UIEffect uiEffect in textUiEffects)
                uiEffect.color = material.color;
            
            BeforeHealthValue = HealthStat.Value;
        }
    }
}
