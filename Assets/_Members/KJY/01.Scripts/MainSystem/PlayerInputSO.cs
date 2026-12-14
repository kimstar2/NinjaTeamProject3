using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.KJY._01.Scripts.MainSystem
{
    [CreateAssetMenu(fileName = "PlayerInput data", menuName = "KJY/MainSystem/PlayerInput data", order = 0)]
    public class PlayerInputSO : ScriptableObject, Controls.IPlayerActions
    {
        #region Default Setting

        private Controls _controls;
        public void SetEnable()
        {
            if (_controls == null)
            {
                _controls = new Controls();
                _controls.Player.SetCallbacks(this);
            }
            _controls.Player.Enable();
        }
        private bool _paused;
        private bool _attackHeld;

        public void SetDisable()
        {
            _attackHeld = false;
            _paused = false;
            _controls?.Player.Disable();
        }

        public void SetPaused(bool paused)
        {
            // 액션 맵을 끄면 충전 중인 공격도 canceled로 처리된다.
            _paused = paused;
            if (paused)
            {
                InputDir = Vector3.zero;
                return;
            }

            if (_controls == null || !_controls.Player.enabled) return;
            InputDir = _controls.Player.Move.ReadValue<Vector2>();
            LookPos = _controls.Player.Look.ReadValue<Vector2>();
        }

        #endregion

        public Vector3 InputDir {get; private set;}
        public Vector3 LookPos {get; private set;}

        public event Action<bool> OnAttackPressed;
        public event Action OnRClickPressed;
        
        public event Action OnJumpPressed;
        public event Action OnLShiftPressed;
        public event Action<int> OnWeaponChangeKeyPressed;

        public void OnMove(InputAction.CallbackContext context)
        {
            if (_paused) return;
            InputDir = context.ReadValue<Vector2>();
        }

        public void OnLook(InputAction.CallbackContext context)
        {
            if (_paused) return;
            LookPos = context.ReadValue<Vector2>();
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (_paused) return;
            if (context.performed && !_attackHeld)
            {
                _attackHeld = true;
                OnAttackPressed?.Invoke(true);
            }
            else if (context.canceled && _attackHeld)
            {
                _attackHeld = false;
                OnAttackPressed?.Invoke(false);
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (!_paused && context.performed)
                OnJumpPressed?.Invoke();
        }

        public void OnLShift(InputAction.CallbackContext context)
        {
            if (!_paused && context.performed)
                OnLShiftPressed?.Invoke();
        }

        public void OnRClick(InputAction.CallbackContext context)
        {
            if (!_paused && context.performed)
                OnRClickPressed?.Invoke();
        }

        public void OnWeaponChange(InputAction.CallbackContext context)
        {
            if (!_paused && context.performed)
            {
                int index = context.action.GetBindingIndexForControl(context.control);
                OnWeaponChangeKeyPressed?.Invoke(index);
            }
        }
    }
}