using System;
using System.Collections.Generic;
using _Members.KJY._01.Scripts.Mono;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using Coffee.UIEffects;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;

namespace _Members.KJY._01.Scripts.UI
{
    public class StatValueGraph : MonoBehaviour
    {
        [SerializeField] private AgentStats agentStats;
        [SerializeField] private StatType statType;
        [SerializeField] private bool onStartCheck;
        [SerializeField] private int maxColumn;
        
        [Header("Graph Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private LineRenderer graphLine;
        [SerializeField] private float checkingInterval;
        
        [Header("Text Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private UIEffect[] textUiEffects;
        [SerializeField] private Material material;
        
        private RectTransform _vitalRect;
        private bool _isChecking;
        
        public readonly Queue<float> GraphValues = new();
        public StatUnit Stat {get; private set;}
        public float BeforeStatValue {get; private set;}
        public float HalfHeight => _vitalRect.sizeDelta.y / 2f;

        private void Awake()
        {
            _vitalRect = transform as RectTransform;
        }

        private void Start()
        {
            if (agentStats.TryGetStat(statType, out var h))
                Stat = h;
            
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
            
            GraphValues.Enqueue(Stat.Value / Stat.maxValue * HalfHeight * 2);
            graphLine.positionCount = GraphValues.Count;
            
            float[] graphArr = GraphValues.ToArray();
            for (int i = 0; i < GraphValues.Count; i++)
                graphLine.SetPosition(i,new Vector3(_vitalRect.sizeDelta.x/maxColumn * i, graphArr[i]));
            
            graphLine.material = material;
            foreach (UIEffect uiEffect in textUiEffects)
                uiEffect.color = material.color;
            
            BeforeStatValue = Stat.Value;
        }
    }
}
