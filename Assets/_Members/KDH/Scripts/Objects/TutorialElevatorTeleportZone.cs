using _Members.KDH.Scripts.Map;
using _Members.KDH.Scripts.UI;
using _Members.KJY._01.Scripts.Player;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine.SceneManagement;

namespace _Members.KDH.Scripts.Object
{
    public class TutorialElevatorTeleportZone : ElevatorTeleportZone
    {
        protected override async UniTask TeleportAsync(CancellationToken token)
        {
            try
            {
                _isRunning = true;
                _hasTeleported = false;

                await UniTask.WaitForSeconds(firstDelay, cancellationToken: token);
                await consoleElevator.CloseDoors(token);
                await FadeInOutUI.FadeIn(token);

                PlayerController player = FindFirstObjectByType<PlayerController>();
                elevators?.ExtinctionAll(elevator);
                SceneManager.LoadScene("KDH");
                gameObject.transform.position = player.gameObject.transform.position;
                _hasTeleported = true;

                await UniTask.WaitForSeconds(interval, cancellationToken: token);
                await FadeInOutUI.FadeOut(destroyCancellationToken);
                await consoleElevator.OpenDoors(token);

                elevator.Extinction();
                _isRunning = false;
            }
            catch (OperationCanceledException)
            {
                if (_hasTeleported)
                    consoleElevator.OpenDoorContinue(token).Forget();
            }
        }
    }
}
