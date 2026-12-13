using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Utils
{
    
    public class WaitOnPlay : MonoBehaviour
    {
        [SerializeField] private bool playOnAwake;
        [SerializeField] private WaitOnPlayGroup[] waitOnPlay;
        private CancellationTokenSource _cts;

        private void Awake()
        {
            if (playOnAwake)
                Play();
        }

        public void Play()
        {
            _cts?.KillToken();
            _cts = new CancellationTokenSource();
            PlayAsync(_cts.Token).Forget();
        }

        private async UniTaskVoid PlayAsync(CancellationToken ct)
        {
            foreach (WaitOnPlayGroup g in waitOnPlay)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(g.waitTime), cancellationToken: ct);
                g.playEvent?.Invoke();
            }
        }

        private void OnDestroy()
        {
            _cts?.KillToken();
        }
    }
}