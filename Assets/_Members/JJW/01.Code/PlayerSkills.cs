using UnityEngine;

namespace _Members.JJW._01.Code
{
    public abstract class PlayerSkills : MonoBehaviour
    {
        public void UseSkill()
        {
            if (isActiveAndEnabled)
                OnUseSkill();
        }

        protected abstract void OnUseSkill();
    }
}
