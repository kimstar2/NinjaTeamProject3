using _Members.KJY._01.Scripts.Agent;
using _Members.KJY._01.Scripts.Agent.Combat.Weapon;
using _Members.KJY._01.Scripts.MainSystem;
using _Members.KJY._01.Scripts.Player.Stats;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _Members.KJY._01.Scripts.Stat;
using _Members.PJH._01.Script.Skill;
using _TevLib.ModuleSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.KJY._01.Scripts.Player
{
    public class PlayerController : AbstractAgent
    {
        [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }

        [Header("Movement Setting")]
        [SerializeField] private float baseSpeed;

        [Header("Hand Setting")] 
        [SerializeField] private float rotAcc;
        
        public AgentWeaponHandler WeaponHandler { get; private set; }
        public IMoveable Mover { get; private set; }
        public IDash Dasher {get; private set;}
        public Camera Camera { get; private set; }
        public AgentStats AgentStats { get; private set; }
        public Vector2 AimDirection => FacingDirection;

        private bool CanMove => !Dasher.IsDashing && !IsStunned;
        private bool IsStunned => _statusEffects != null && _statusEffects.IsStunned;

        private StatUnit _speedStat;
        private StatusEffects _statusEffects;
        
        protected override void InitializeModules()
        {
            base.InitializeModules();

            Camera = Camera.main;

            Mover = GetModule<IMoveable>();
            WeaponHandler = GetModule<AgentWeaponHandler>();
            Dasher = GetModule<IDash>();
            AgentStats = GetModule<AgentStats>();
            _statusEffects = GetModule<StatusEffects>();
            
            InitStats();
        }

        private void InitStats()
        {
            AgentStats.TryGetStat(StatType.Speed, out _speedStat);
        }

        private void Update()
        {
            if (CanMove)
            {
                Mover.SetSpeed(_speedStat.Value);
                Mover.SetDirection(PlayerInput.InputDir);
            }
            else if (IsStunned)
            {
                Mover.SetDirection(Vector2.zero);
            }

            SetAngle();
        }

        private void OnEnable()
        {
            PlayerInput.SetEnable();

            PlayerInput.OnAttackPressed += HandleAttack;
            PlayerInput.OnLShiftPressed += DashWithMoveDir;
            PlayerInput.OnJumpPressed += DashWithMoveDir;
            PlayerInput.OnRClickPressed += DashWithMouseDir;
            PlayerInput.OnWeaponChangeKeyPressed += HandleWeaponChanged;
        }

        private void OnDisable()
        {
            PlayerInput.OnAttackPressed -= HandleAttack;
            PlayerInput.OnLShiftPressed -= DashWithMoveDir;
            PlayerInput.OnJumpPressed -= DashWithMoveDir;
            PlayerInput.OnRClickPressed -= DashWithMouseDir;
            PlayerInput.OnWeaponChangeKeyPressed -= HandleWeaponChanged;

            PlayerInput.SetDisable();
        }
        
        #region Handle

        protected override void HandleDead()
        {
            base.HandleDead();
            enabled = false;

            if (Dasher is AgentDash dash)
                dash.enabled = false;
            if (GetModule<EnemyStealer>() is EnemyStealer stealer)
                stealer.enabled = false;

            Mover.SetDirection(Vector2.zero);
            Rigidbody2D body = Mover.RbCompo;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            body.simulated = false;
        }
        
        private void HandleAttack(bool attacking)
        {
            if (attacking && IsStunned) return;
            WeaponHandler.Attack(new AttackData(WorldMousePosition(),attacking));
        }

        private void DashWithMoveDir()
        {
            if (IsStunned) return;
            Dasher.Dash(Mover.MoveDir);
        }

        private void DashWithMouseDir()
        {
            if (IsStunned) return;
            Dasher.Dash(FacingDirection);
        }

        
        #endregion

        #region Helper
        
        public Vector2 WorldMousePosition()
            => Camera.ScreenToWorldPoint(PlayerInput.LookPos);
        
        private void SetAngle()
        {
            FacingDirection = ((Vector3)WorldMousePosition() - transform.position).normalized;
            float zAngle = AgentUtil.GetZAngle(FacingDirection);
            float lerpAngle = Mathf.LerpAngle(WeaponHandler.transform.localEulerAngles.z, zAngle,1 - Mathf.Pow(1 - Time.fixedDeltaTime * rotAcc, 3));
            // 1 - mathf.Pow ~~ 이거는 easeOutCubic 함수임
            WeaponHandler.SetZAngle(lerpAngle);
        }
        
        private void HandleWeaponChanged(int weaponIndex)
        {
            
            WeaponHandler.ChangeWeapon((WeaponType)weaponIndex);
            
        }
        
        #endregion
    }
}
