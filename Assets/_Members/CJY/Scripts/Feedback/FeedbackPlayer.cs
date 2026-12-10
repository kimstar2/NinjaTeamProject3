using UnityEngine;

namespace _Members.CJY.Scripts.Feedback
{
    public class FeedbackPlayer : MonoBehaviour
    {
        private AbstractFeedback[] _feedbacks;

        private void Awake()
        {
            _feedbacks = GetComponents<AbstractFeedback>();
        }

        public void PlayFeedback()
        {
            foreach (AbstractFeedback feedback in _feedbacks)
                feedback.CreateFeedback();
        }

        public void StopFeedback()
        {
            foreach (AbstractFeedback feedback in _feedbacks)
                feedback.FinishFeedback();
        }
    }
}
