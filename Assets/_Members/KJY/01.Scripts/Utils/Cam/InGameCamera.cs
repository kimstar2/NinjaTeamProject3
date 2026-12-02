using Unity.Cinemachine;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Utils.Cam
{
    public class InGameCamera : MonoBehaviour
    {
        [field:SerializeField] public CinemachineCamera CinemachineCamera { get; private set; }
    }
}