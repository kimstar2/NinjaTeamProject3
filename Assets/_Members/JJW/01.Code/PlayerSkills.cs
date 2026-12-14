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

        // 각 스킬이 잔상, 투사체, 추가 피해까지 모두 끝났을 때만 반환한다.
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
