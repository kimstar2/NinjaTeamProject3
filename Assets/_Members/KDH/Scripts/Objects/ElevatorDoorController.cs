using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    public class ElevatorDoorController : MonoBehaviour
    {
        [SerializeField] private List<ElevatorDoor> doors = new List<ElevatorDoor>();

        public UniTask CloseDoors(CancellationToken token) => UniTask.WhenAll(doors.Select(door => door.CloseDoor(token)));

        public UniTask OpenDoors(CancellationToken token) => UniTask.WhenAll(doors.Select(door => door.OpenDoor(token)));

        public UniTask OpenDoorContinue(CancellationToken token)
            => UniTask.WhenAll(doors.Select(door => door.OpenDoorContinue(token)));
    }
}
