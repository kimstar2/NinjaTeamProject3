using UnityEngine;
using _TevLib.ServiceLocatorSystem.PoolService;
using _TevLib.FeedbackSystem.Feedbacks;

namespace _Members.JJW._01.Code
{
    public abstract class PlayerSkills : MonoBehaviour, IPoolable
    {
        [SerializeField] private SoundFeedback castSound;

        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        public abstract bool CanReturnToPool { get; }
        public virtual void ResetItem() { }

        public void UseSkill()
        {
            if (!isActiveAndEnabled) return;
            if (castSound != null) castSound.PlayFeedback();
            OnUseSkill();
        }

        protected abstract void OnUseSkill();
    }
}
