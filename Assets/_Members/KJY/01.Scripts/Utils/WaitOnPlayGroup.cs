using System;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.Utils
{
    [Serializable]
    public struct WaitOnPlayGroup
    {
        public float waitTime;
        public UnityEvent playEvent;
    }
}