using System.Collections.Generic;
using _Members.KJY._01.Scripts.Player;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _Members.KJY._01.Scripts.Stat;
using UnityEngine;
using _TevLib.FeedbackSystem.Feedbacks;

namespace _Members.JJW._01.Code
{
    public class EzrealSkill : PlayerSkills
    {
        private PlayerController _playerController;
        private SandevistanAbility _sandevistan;
        private bool Frozen => _sandevistan != null && _sandevistan.IsActive;
        [SerializeField] private SkillGuides guides = new();
        [SerializeField] private Rigidbody2D bulletPrefab;
        [SerializeField] private SoundFeedback[] releaseSound;
        [SerializeField] private float speed = 25f;
        [SerializeField] private float lifetime = 4f;
        [SerializeField, Range(0f, 90f)] private float spreadAngle = 25f;
        [SerializeField, Range(0f, 1f)] private float chargeSlowAmount = 0.5f;
        [SerializeField] private Transform player;
        [SerializeField] private SpriteRenderer playerSprite;

        [field: Header("Ezreal Camera")]
        [field: SerializeField, Range(0f, 0.5f)] public float ChargeZoomAmount { get; private set; } = 0.1f;
        [field: SerializeField, Min(0f)] public float ChargeShakeAmplitude { get; private set; } = 0.08f;
        [field: SerializeField, Min(0f)] public float FireShakeAmplitude { get; private set; } = 0.48f;

        private Animator _animator;
        private StatUnit _speedStat;
        private StatModifier _chargeSlow;
        private EzrealCameraFeedback _cameraFeedback;
        private bool _isCharging;
        private bool _chargeRequested;

        public override bool CanReturnToPool => !_chargeRequested && !_isCharging && _activeBullets.Count == 0;

        private readonly Queue<Rigidbody2D> _availableBullets = new();
        private readonly List<(Rigidbody2D Bullet, float ReturnAt, Vector2 Velocity)> _activeBullets = new();

        private void Awake()
        {
            _playerController = GetComponentInParent<PlayerController>();
            _sandevistan = GetComponentInParent<SandevistanAbility>();
            _animator = GetComponentInChildren<Animator>();
            for (int i = 0; i < 3; i++)
            {
                _availableBullets.Enqueue(CreateBullet());
            }
        }

        protected override void OnUseSkill()
        {
            if (_animator != null)
                EzrealCharge();
            else
                OnEzrealSkill();
        }

        public void EzrealCharge()
        {
            _chargeRequested = true;
            _animator.SetTrigger("EzrealCharge");
        }

        public void BeginChargeSlow()
        {
            if (!isActiveAndEnabled || _isCharging)
                return;

            _chargeRequested = false;
            _isCharging = true;
            FindCameraFeedback();
            if (_cameraFeedback != null)
                _cameraFeedback.BeginCharge(this);

            if (_playerController == null)
                return;

            AgentStats stats = _playerController.AgentStats;
            if (stats == null || !stats.TryGetStat(StatType.Speed, out _speedStat))
                return;

            _chargeSlow = new StatModifier(-chargeSlowAmount, StatModType.PercentMulti, this);
            _speedStat.AddModifier(_chargeSlow);
        }

        private void EndChargeSlow()
        {
            guides.Clear();
            _chargeRequested = false;
            _isCharging = false;
            if (_chargeSlow == null)
                return;

            _speedStat.RemoveModifier(_chargeSlow);
            _chargeSlow = null;
        }

        public void OnEzrealSkill()
        {
            OnEzrealSkill(_playerController != null ? _playerController.AimDirection : Vector2.zero);
        }

        public void OnEzrealSkill(Vector2 direction)
        {
            if (!isActiveAndEnabled || direction == Vector2.zero)
            {
                CancelCharge();
                return;
            }

            EndChargeSlow();
            float centerAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            var comboStatApplier = _playerController != null ? _playerController.GetModule<ComboStatApplier>() : null;

            foreach (SoundFeedback rs in releaseSound)
            {
                rs.PlayFeedback();
            }
            Fire(centerAngle, comboStatApplier);
            Fire(centerAngle + spreadAngle, comboStatApplier);
            Fire(centerAngle - spreadAngle, comboStatApplier);

            FindCameraFeedback();
            if (_cameraFeedback != null)
                _cameraFeedback.PlayShot(this, direction);
        }

        private void FindCameraFeedback()
        {
            var feedback = EzrealCameraFeedback.ForCamera(Camera.main);
            if (_cameraFeedback != null && _cameraFeedback != feedback)
                _cameraFeedback.StopEffect(this);
            _cameraFeedback = feedback;
        }

        private void CancelCharge()
        {
            EndChargeSlow();
            if (_cameraFeedback != null)
                _cameraFeedback.StopEffect(this);
        }

        private void Fire(float angle, ComboStatApplier comboStatApplier)
        {
            Rigidbody2D bullet = _availableBullets.Count > 0
                ? _availableBullets.Dequeue()
                : CreateBullet();

            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            Vector2 direction = rotation * Vector3.right;

            if (bullet.TryGetComponent<EzrealAttack>(out var attack))
                attack.SetComboStatApplier(comboStatApplier, _sandevistan);

            bullet.transform.SetPositionAndRotation(transform.position, rotation);
            bullet.gameObject.SetActive(true);
            Vector2 velocity = direction * speed;
            bullet.linearVelocity = velocity;
            bullet.simulated = !Frozen;
            _activeBullets.Add((bullet, Time.time + lifetime, velocity));
        }

        private Rigidbody2D CreateBullet()
        {
            Rigidbody2D bullet = Instantiate(bulletPrefab);
            bullet.gameObject.SetActive(false);
            return bullet;
        }

        private void LateUpdate()
        {
            if (!_isCharging || _playerController == null || _animator == null) return;
            var state = _animator.GetCurrentAnimatorStateInfo(0);
            guides.Aim(transform, _playerController.AimDirection,
                spreadAngle, Mathf.Clamp01(state.normalizedTime));
        }

        private void FixedUpdate()
        {
            bool frozen = Frozen;
            for (int i = 0; i < _activeBullets.Count; i++)
            {
                var shot = _activeBullets[i];
                bool wasFrozen = !shot.Bullet.simulated;
                if (wasFrozen == frozen) continue;
                if (frozen) shot.Velocity = shot.Bullet.linearVelocity;
                shot.Bullet.simulated = !frozen;
                if (!frozen) shot.Bullet.linearVelocity = shot.Velocity;
                _activeBullets[i] = shot;
            }
        }

        private void Update()
        {
            if (_isCharging && (_animator == null || !_animator.isActiveAndEnabled ||
                !_animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.EzrealCharge")))
            {
                CancelCharge();
            }

            for (int i = _activeBullets.Count - 1; i >= 0; i--)
            {
                if (Frozen)
                {
                    var shot = _activeBullets[i];
                    shot.ReturnAt += Time.deltaTime;
                    _activeBullets[i] = shot;
                }
                else if (Time.time >= _activeBullets[i].ReturnAt)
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

            bullet.simulated = true;
            bullet.linearVelocity = Vector2.zero;
            bullet.angularVelocity = 0f;
            bullet.gameObject.SetActive(false);
            _availableBullets.Enqueue(bullet);
        }

        private void OnDisable()
        {
            CancelCharge();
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
