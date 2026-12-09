using UnityEngine;

namespace _Members.KDH.Scripts.CoreLib
{
    public abstract class AbstractFeedback : MonoBehaviour
    {
        public abstract void CreateFeedback();
        public abstract void StopFeedback();
    }
}
