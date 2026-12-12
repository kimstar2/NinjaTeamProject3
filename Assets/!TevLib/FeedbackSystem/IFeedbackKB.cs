using UnityEngine;

namespace _TevLib.FeedbackSystem
{
    public interface IFeedbackKB
    {
        void SetKnockback(Vector2 direction, float force);
    }
}