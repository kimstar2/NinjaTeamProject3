using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace _Members.KDH.Scripts.CoreLib
{
    public class FeedbackPlayer : MonoBehaviour
    {
        private List<AbstractFeedback> _feedbacks = new List<AbstractFeedback>();

        private void Start()
        {
            _feedbacks = GetComponentsInChildren<AbstractFeedback>().ToList();
        }

        public void PlayAllFeedback()
        {
            foreach (var feedback in _feedbacks)
            {
                feedback.CreateFeedback();
            }
        }

        public void StopAllFeedback()
        {
            foreach (var feedback in _feedbacks)
            {
                feedback.StopFeedback();
            }
        }
    }
}
