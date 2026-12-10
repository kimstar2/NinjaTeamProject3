using System.Collections.Generic;
using _Members.KJY._01.Scripts.Player;
using UnityEngine;

namespace _Members.JJW._01.Code
{
    public class EzrealSkill : MonoBehaviour
    {
        private PlayerController _playerController;
        [SerializeField] private Rigidbody2D bulletPrefab;
        [SerializeField] private float speed = 25f;
        [SerializeField] private float lifetime = 4f;
        [SerializeField, Range(0f, 90f)] private float spreadAngle = 25f;
        [SerializeField] private Transform player;
        [SerializeField] private SpriteRenderer playerSprite;
        private Animator _animator;

        private readonly Queue<Rigidbody2D> _availableBullets = new();
        private readonly List<(Rigidbody2D Bullet, float ReturnAt)> _activeBullets = new();

        private void Awake()
        {
            _playerController = GetComponentInParent<PlayerController>();
            _animator = GetComponentInChildren<Animator>();
            for (int i = 0; i < 3; i++)
            {
                _availableBullets.Enqueue(CreateBullet());
            }
        }

        public void EzrealCharge()
        {
            _animator.SetTrigger("EzrealCharge");
        }

        public void OnEzrealSkill()
        {
            if (_playerController == null)
                return;

            OnEzrealSkill(_playerController.AimDirection);
        }

        public void OnEzrealSkill(Vector2 direction)
        {
            if (!isActiveAndEnabled || direction == Vector2.zero)
                return;

            float centerAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            Fire(centerAngle);
            Fire(centerAngle + spreadAngle);
            Fire(centerAngle - spreadAngle);
        }

        private void Fire(float angle)
        {
            Rigidbody2D bullet = _availableBullets.Count > 0
                ? _availableBullets.Dequeue()
                : CreateBullet();

            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            Vector2 direction = rotation * Vector3.right;

            bullet.transform.SetPositionAndRotation(transform.position, rotation);
            bullet.gameObject.SetActive(true);
            bullet.linearVelocity = direction * speed;

            _activeBullets.Add((bullet, Time.time + lifetime));
        }

        private Rigidbody2D CreateBullet()
        {
            Rigidbody2D bullet = Instantiate(bulletPrefab);
            bullet.gameObject.SetActive(false);
            return bullet;
        }

        private void Update()
        {
            for (int i = _activeBullets.Count - 1; i >= 0; i--)
            {
                if (Time.time >= _activeBullets[i].ReturnAt)
                {
                    ReturnBullet(i);
                }
            }
        }

        private void ReturnBullet(int index)
        {
            Rigidbody2D bullet = _activeBullets[index].Bullet;
            _activeBullets.RemoveAt(index);

            if (bullet == null)
                return;

            bullet.linearVelocity = Vector2.zero;
            bullet.angularVelocity = 0f;
            bullet.gameObject.SetActive(false);
            _availableBullets.Enqueue(bullet);
        }

        private void OnDisable()
        {
            for (int i = _activeBullets.Count - 1; i >= 0; i--)
            {
                ReturnBullet(i);
            }
        }

        private void OnDestroy()
        {
            foreach (Rigidbody2D bullet in _availableBullets)
            {
                if (bullet != null)
                {
                    Destroy(bullet.gameObject);
                }
            }
        }
    }
}
