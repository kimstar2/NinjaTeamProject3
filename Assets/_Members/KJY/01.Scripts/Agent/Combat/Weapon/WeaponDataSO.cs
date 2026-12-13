using NaughtyAttributes;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Combat.Weapon
{
    [CreateAssetMenu(fileName = "Weapon Data", menuName = "KJY/Weapon/Weapon Data", order = 0)]
    public class WeaponDataSO : ScriptableObject
    {
        [field: SerializeField] public string WeaponName { get; private set; }
        [field: SerializeField] public AbstractWeapon Weapon { get; private set; }
        [field: SerializeField] public WeaponType WeaponType{ get; private set; }
        
        [field:Header("View Setting")]
        [field:HorizontalLine(color:EColor.Gray)]
        [field: SerializeField] public Sprite WeaponImage { get; private set; }

        [field:ColorUsage(true, true)] // 미친이런개사기기능이있었다고?
        [field:SerializeField] public Color WeaponColor { get; private set; } = Color.white;
    }
}
