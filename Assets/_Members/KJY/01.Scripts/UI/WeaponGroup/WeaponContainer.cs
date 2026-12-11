using _Members.KJY._01.Scripts.Mono;
using Coffee.UIEffects;
using UnityEngine;

namespace _Members.KJY._01.Scripts.UI.WeaponGroup
{
    public class WeaponContainer : MonoBehaviour
    {
        [field:SerializeField ] public UIEffect UIEffect { get; private set; }
        [field: SerializeField] public MonoImage WeaponImage {get; private set;}
        
    }
}