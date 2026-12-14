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
        protected bool _isRunning;
        protected bool _hasTeleported;
        protected MapLoader _mapLoader;
        protected CancellationTokenSource _token;

        [Header("Components")]
        [SerializeField] protected MapType mapType;
        [SerializeField] protected Elevator elevator;
        [SerializeField] protected ElevatorAll elevators;
        [SerializeField] protected ElevatorDoorController consoleElevator;

        [Header("Settings")]
        [SerializeField] protected float firstDelay;
        [SerializeField] protected float interval;

        protected virtual void Awake()
        {
            var parentElevator = GetComponentInParent<Elevator>();
            if (parentElevator != null)
                elevator = parentElevator;

            var parentElevators = GetComponentInParent<ElevatorAll>();
            if (parentElevators != null)
                elevators = parentElevators;
        }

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

        protected async virtual UniTask TeleportAsync(CancellationToken token)
        {
            try
            {
                _isRunning = true;
                _hasTeleported = false;

                await UniTask.WaitForSeconds(firstDelay, cancellationToken: token);
                await consoleElevator.CloseDoors(token);
                await FadeInOutUI.FadeIn(token);

                PlayerController player = FindFirstObjectByType<PlayerController>();
                if (elevators != null)
                    elevators.ExtinctionAll(elevator);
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