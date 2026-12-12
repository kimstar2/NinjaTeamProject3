using _Members.KDH.Scripts.Map;
using _Members.KDH.Scripts.UI;
using _Members.KJY._01.Scripts.Player;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace _Members.KDH.Scripts.Object
{
    public class ElevatorTeleportZone : MonoBehaviour
    {
        private bool _isRunning;
        private bool _hasTeleported;
        private MapLoader _mapLoader;
        private CancellationTokenSource _token;

        [Header("Components")]
        [SerializeField] private MapType mapType;
        [SerializeField] private Elevator elevator;
        [SerializeField] private ElevatorAll elevators;
        [SerializeField] private ElevatorDoorController consoleElevator;

        [Header("Settings")]
        [SerializeField] private float firstDelay;
        [SerializeField] private float interval;

        private void Start()
        {
            _mapLoader = FindFirstObjectByType<MapLoader>();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            TeleportAsync(NewToken()).Forget();
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (_isRunning)
            {
                consoleElevator.OpenDoorContinue(NewToken()).Forget();
            }

            if (_hasTeleported)
            {
                elevator.Extinction();
            }
        }

        private void OnDisable()
        {
            CancelToken();
        }

        private async UniTask TeleportAsync(CancellationToken token)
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
                _mapLoader.MapLoad(MapLoader.MapList.GetRandomMap(mapType));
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

        private CancellationToken NewToken()
        {
            CancelToken();
            _token = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            return _token.Token;
        }

        private void CancelToken()
        {
            _token?.Cancel();
            _token?.Dispose();
            _token = null;
        }
    }
}
