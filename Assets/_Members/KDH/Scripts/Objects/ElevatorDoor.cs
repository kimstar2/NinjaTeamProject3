using Cysharp.Threading.Tasks;
using System.Collections;
using System.Threading;
using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    public class ElevatorDoor : MonoBehaviour
    {
        [SerializeField] private GameObject door;
        [SerializeField] private Vector3 startScaleValue; 
        [SerializeField] private Vector3 endScaleValue;
        [SerializeField, Min(1f)] private float intensity;
        [SerializeField] private float duration;

        public async UniTask CloseDoor(CancellationToken token)
        {
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += intensity * Time.deltaTime;
                float t = elapsed / duration;
                door.transform.localScale = Vector3.Lerp(startScaleValue, endScaleValue, t);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }

        public async UniTask OpenDoor(CancellationToken token)
        {
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += intensity * Time.deltaTime;
                float t = elapsed / duration;
                door.transform.localScale = Vector3.Lerp(endScaleValue, startScaleValue, t);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }
        }

        public async UniTask OpenDoorContinue(CancellationToken token)
        {
            float elapsed = 0;

            while (elapsed < duration)
            {
                elapsed += intensity * Time.deltaTime;
                float t = elapsed / duration;
                door.transform.localScale = Vector3.Lerp(door.transform.localScale, startScaleValue, t);
                await UniTask.Yield(PlayerLoopTiming.Update, cancellationToken: token);
            }
        }
    }
}
