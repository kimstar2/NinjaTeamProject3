using System.Net.Sockets;
using System.Threading;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Utils
{
    public static class TaskUtil
    {
        public static void KillToken(this CancellationTokenSource cts)
        {
                cts.Cancel();
            cts.Dispose();
            
        }   
    }
}