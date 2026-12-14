using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Player.Stats.Combo;
using _TevLib.ModuleSystem;
using UnityEngine;
using BossHealth = _Members.CJY.Scripts.BossHealth;

namespace _Members.JJW._01.Code
{
    public class BulletStorm : PlayerSkills, IInitModule
    {
        public ModuleOwner Owner { get; private set; }

        [field:SerializeField] public float AttackInterval { get; private set; }= 0.4f;
        [field: SerializeField] public float StormDuration { get; private set; } = 7f;

        [SerializeField] private BaseOverlap attackOverlap;
        [SerializeField] private GameObject bulletStormEffect;
        [SerializeField] private float damage;
        
        private int _activationFrame;
        private float _duration;
        private float _damageDuration;
        private ComboStatApplier _comboStatApplier;

        public override bool CanReturnToPool => !bulletStormEffect.activeSelf;

        public void Init(ModuleOwner owner)
        {
            Owner = owner;
            bulletStormEffect.SetActive(false);
            _comboStatApplier = owner.GetModule<ComboStatApplier>();
        }

        protected override void OnUseSkill() => OnBulletStorm();

        public void OnBulletStorm()
        {
            Debug.Log("지옥불 난사");

            _activationFrame = Time.frameCount;
            _duration = 0f;
            _damageDuration = 0f;

            bulletStormEffect.SetActive(true);
            AttackBulletStorm();
        }

        public void OffBulletStorm()
        {
            bulletStormEffect.SetActive(false);
        }

        private void Update()
        {
            // 첫 타격은 발동 즉시 처리하므로 다음 프레임부터 간격을 잰다.
            if (!bulletStormEffect.activeSelf || Time.frameCount == _activationFrame)
                return;

            _duration += Time.deltaTime;

            if (_duration >= StormDuration)
            {
                OffBulletStorm();
                return;
            }

            _damageDuration += Time.deltaTime;

            if (_damageDuration >= AttackInterval)
            {
                _damageDuration %= AttackInterval;
                AttackBulletStorm();
            }
        }

        private void AttackBulletStorm()
        {
            var sandevistan = GetComponentInParent<SandevistanAbility>();
            attackOverlap.Detect();

            for (int i = 0; i < attackOverlap.Count; i++)
            {
                if (attackOverlap.Result[i].TryGetComponent(out IDamageable damageable))
                {
                    DamageData damageData = new DamageData(damage, Vector2.zero);
                    if (sandevistan != null && sandevistan.IsActive)
                    {
                        if (damageable.OwnerAgent == null && damageable is not BossHealth) continue;
                        var target = damageable is BossHealth boss
                            ? new MissileTarget(boss, attackOverlap.Result[i])
                            : new MissileTarget(damageable.OwnerAgent);
                        if (!target.TryHit(damage, Vector2.zero, null, sandevistan)) continue;
                    }
                    else
                    {
                        damageable.ApplyDamage(damageData);
                    }

                    if (_comboStatApplier != null)
                        _comboStatApplier.ApplyCombo(damageData);
                }
            }
        }
    }
}
