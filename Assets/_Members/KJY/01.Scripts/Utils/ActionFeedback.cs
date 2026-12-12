using _TevLib.FeedbackSystem;
using UnityEngine;
using UnityEngine.Events;

namespace _Members.KJY._01.Scripts.Utils
{
    public class ActionFeedback : AbstractFeedback
    {
        [SerializeField] private UnityEvent onFeedback;
        public override void PlayFeedback()
        {
            onFeedback?.Invoke();
        }

        public override void StopFeedback() { }
    }
}