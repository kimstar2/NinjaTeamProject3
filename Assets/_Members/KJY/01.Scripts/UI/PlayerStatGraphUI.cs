using System;
using System.Collections.Generic;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Stat;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;

namespace _Members.KJY._01.Scripts.UI
{
    public class PlayerStatGraphUI : MonoBehaviour
    {
        [SerializeField] private StatType getType;
        [SerializeField] private AgentStats agentStats;
        [SerializeField] private bool onStartCheck;
        [SerializeField] private int maxColumn;
        
        [Header("Graph Setting")]
        [HorizontalLine(color:EColor.Gray)]
        [SerializeField] private LineRenderer graphLine;
        [SerializeField] private float checkingInterval;
        [SerializeField] private float graphInterval;
        [SerializeField] private float yMulti;
        private bool _isChecking;
        
        public readonly Queue<float> GraphValues = new();
        public StatUnit CheckUnit {get; private set;}

        private void Start()
        {
            if (agentStats.TryGetStat(getType, out var statUnit))
                CheckUnit = statUnit;
            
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
                UpdateGraph();
                await UniTask.Delay(TimeSpan.FromSeconds(checkingInterval));
            }
        }

        private void UpdateGraph()
        {
            if (GraphValues.Count > maxColumn)
                GraphValues.Dequeue();
            
            GraphValues.Enqueue(CheckUnit.Value);
            graphLine.positionCount = GraphValues.Count;
            
            float[] graphArr = GraphValues.ToArray();
            for (int i = 0; i < GraphValues.Count; i++)
                graphLine.SetPosition(i,new Vector3(graphInterval * i, graphArr[i] * yMulti));
        }
    }
}