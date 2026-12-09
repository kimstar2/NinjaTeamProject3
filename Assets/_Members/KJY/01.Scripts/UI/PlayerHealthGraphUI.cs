using System;
using System.Collections.Generic;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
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
        [SerializeField] private float graphInterval;
        [SerializeField] private float yMulti;
        private RectTransform _vitalRect;
        private bool _isChecking;
        
        public readonly Queue<float> GraphValues = new();
        public StatUnit HealthStat {get; private set;}
        public StatUnit MaxHealthStat {get; private set;}
        public float BeforeStatValue {get; private set;}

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
            while (_isChecking)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(checkingInterval));
                UpdateGraph();
            }
        }

        private void UpdateGraph()
        {
            if (GraphValues.Count > maxColumn)
                GraphValues.Dequeue();
            
            float diff = Mathf.Abs(BeforeStatValue - HealthStat.Value);
            float halfHeight = _vitalRect.sizeDelta.y / 2f;
            GraphValues.Enqueue(diff / MaxHealthStat.Value * halfHeight + halfHeight);
            
            graphLine.positionCount = GraphValues.Count;
            
            float[] graphArr = GraphValues.ToArray();
            for (int i = 0; i < GraphValues.Count; i++)
                graphLine.SetPosition(i,new Vector3(_vitalRect.sizeDelta.x/maxColumn * i, graphArr[i]));
            
            BeforeStatValue = HealthStat.Value;
        }
    }
}