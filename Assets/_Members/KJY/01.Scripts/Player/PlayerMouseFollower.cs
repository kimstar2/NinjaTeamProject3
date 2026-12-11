using System;
using _Members.KJY._01.Scripts.MainSystem;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Player
{
    public class PlayerMouseFollower : MonoBehaviour
    {
        [SerializeField] private PlayerInputSO playerInput;
        private Camera _camera;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            transform.position = (Vector2)_camera.ScreenToWorldPoint(playerInput.LookPos);
        }
    }
}