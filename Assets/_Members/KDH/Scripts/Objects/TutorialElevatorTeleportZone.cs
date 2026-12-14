using _Members.KDH.Scripts.UI;
using _Members.KJY._01.Scripts.Player;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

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

                PlayerController player = FindFirstObjectByType<PlayerController>();
                elevators?.ExtinctionAll(elevator);
                gameObject.transform.position = player.gameObject.transform.position;
                _hasTeleported = true;
                SceneFader.LoadScene("KDH");

                //await UniTask.WaitForSeconds(interval, cancellationToken: token);
                //await FadeInOutUI.FadeOut(destroyCancellationToken);

                //elevator.Extinction();
                //_isRunning = false;
            }
            catch (OperationCanceledException)
            {
                if (_hasTeleported)
                    consoleElevator.OpenDoorContinue(token).Forget();
            }
        }
    }
}
