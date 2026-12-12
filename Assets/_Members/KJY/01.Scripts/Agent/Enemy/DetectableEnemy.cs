using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.NKY.Scripts.Enemy;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.PoolService;
using UnityEngine;

namespace _Members.KJY._01.Scripts.Agent.Enemy
{
    public class DetectableEnemy : AbstractEnemy, IPoolable
    {
        [field: SerializeField] public BaseOverlap TargetDetector { get; private set; }
        [field: SerializeField] public PoolItemSO Item { get; private set; }
        public GameObject GameObject => gameObject;

        private ChangeState _stateEvent;
        private EnemyState? _pendingInterrupt;
        private bool _rented;
        private bool _releasePending;

        protected override void InitializeBlackboard()
        {
            AgentGraphCompo.SetVariableValue<AbstractEnemy>("AbstractEnemy", this);
            AgentGraphCompo.SetVariableValue("Cooldown", EnemyData.attackCooldown);
            AgentGraphCompo.BlackboardReference.GetVariableValue("Change State", out _stateEvent);
            if (TargetDetector is CircleOverlap circle)
                circle.SetRadius(EnemyData.detectRange);
        }

        public EnemyState GetCombatState(GameObject target)
        {
            if (IsDead) return EnemyState.DEAD;
            if (target == null || !target.activeInHierarchy ||
                !target.TryGetComponent(out AbstractAgent agent) || agent.IsDead)
                return EnemyState.IDLE;

            Vector2 offset = target.transform.position - transform.position;
            if (offset.sqrMagnitude > EnemyData.outDetectRange * EnemyData.outDetectRange)
                return EnemyState.IDLE;

            return offset.sqrMagnitude <= EnemyData.attackRange * EnemyData.attackRange &&
                MoveCompo.CanMoveStraightOnMainThread(transform.position, target.transform.position)
                ? EnemyState.ATTACK : EnemyState.CHASE;
        }

        public override void SendState(EnemyState state)
        {
            if (state == EnemyState.DEAD || (state == EnemyState.HIT && !IsDead))
                _pendingInterrupt = state;
            else if (!IsDead && !_pendingInterrupt.HasValue)
                _stateEvent.SendEventMessage(state);
        }

        protected override void HandleDamageApplied(DamageData damage)
        {
            if (IsDead) return;
            base.HandleDamageApplied(damage);
            if (!IsDead && damage.Damage > 0f)
            {
                InterruptAttack();
                SendState(EnemyState.HIT);
            }
        }

        protected override void HandleDead()
        {
            InterruptAttack();
            base.HandleDead();
            HitBox.HitboxCollider.enabled = false;
            MoveCompo.RbCompo.simulated = false;
        }

        private void InterruptAttack()
        {
            var weapon = WeaponCompo.CurrentWeapon;
            weapon.gameObject.SetActive(false);
            weapon.gameObject.SetActive(true);
        }

        public void RequestRelease() => _releasePending = true;

        private void LateUpdate()
        {
            // A hit can arrive before the graph subscribes to its state channel on the first frame.
            if (_pendingInterrupt.HasValue)
            {
                EnemyState state = _pendingInterrupt.Value;
                _pendingInterrupt = null;
                _stateEvent.SendEventMessage(state);
            }
            if (!_releasePending) return;
            _releasePending = false;
            if (_rented)
            {
                _rented = false;
                ServiceLocator.GetService<IPoolingService>().Push(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            if (AgentGraphCompo == null) return;
            AgentGraphCompo.End();
            MoveCompo.StopAstarMove();
        }

        public void ResetItem()
        {
            _rented = true;
            _pendingInterrupt = null;
            _releasePending = false;
            IsDead = false;
            HitBox.HitboxCollider.enabled = true;
            MoveCompo.RbCompo.simulated = true;
            MoveCompo.RbCompo.linearVelocity = Vector2.zero;
            MoveCompo.SetAddVelocity(Vector2.zero);
            HealthCompo.Init();
            AgentGraphCompo.SetVariableValue<GameObject>("TargetGO", null);
            AgentGraphCompo.SetVariableValue("NextAttackTime", 0f);
            AgentGraphCompo.Restart();
        }
    }
}
