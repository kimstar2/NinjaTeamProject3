using System.Threading;
using _Members.KJY._01.Scripts.Agent.Combat;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.ServiceLocatorSystem.PoolService;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Members.PJH._01.Script.Skill
{
    public abstract class AbstractSkill : MonoBehaviour, IPoolable
    {
        [Header("Skill Info")]
        [field: SerializeField]
        public SkillDataSO SkillData { get; private set; }

        [SerializeField] private Light2D skillLight;
        private SkillDataSO _castSkillData;
        private bool _suppressActivationSound;

        protected SkillDataSO ActiveSkillData => _castSkillData != null
            ? _castSkillData
            : SkillData;

        [field: SerializeField] public PoolItemSO Item { get; private set; }

        protected Animator animator;

        [Header("Radius Info")] protected RangeWarning rangeWarning;
        [field: SerializeField] public Color BaseColor { get; private set; }
        [field: SerializeField] public Color MaxColor { get; private set; }

        private bool isSkillEnd;

        protected virtual void Awake()
        {
            animator = GetComponent<Animator>();
            rangeWarning = GetComponentInChildren<RangeWarning>(includeInactive: true);
        }

        public virtual void UseSkill()
        {
            //IPoolable skill = ServiceLocator.GetService<IPoolingService>().Pop(Item);
            //skill.GameObject.transform.SetPositionAndRotation(transform.position, transform.rotation);

            SkillAnimation();

        }

        public void SetCastSkillData(SkillDataSO data)
        {
            _castSkillData = data;
        }

    public virtual async UniTask UseSkillAsync(CancellationToken token)
        {
            isSkillEnd = false;
            SkillAnimation();
            await UniTask.Yield(PlayerLoopTiming.Update, token);
            await UniTask.WaitUntil(() => isSkillEnd, cancellationToken: token);
        }

        protected virtual void SetWarningShape(Transform warning, Vector2 spriteSize)
        {
        }

        protected async UniTask<bool> CastAfterWarning(CancellationToken token)
        {
            if (token.IsCancellationRequested)
            {
                EndDestroy();
                return false;
            }

            float duration = ActiveSkillData.castTime;
            if (duration <= 0f)
                return true;

            if (rangeWarning != null &&
                rangeWarning.TryGetComponent<SpriteRenderer>(out var renderer) &&
                renderer.sprite != null)
            {
                SetWarningShape(rangeWarning.transform, renderer.sprite.bounds.size);
                rangeWarning.SetActiveTrue();
                rangeWarning.PlayColor(BaseColor, MaxColor, duration);
            }

            bool canceled = await UniTask
                .WaitForSeconds(duration, cancellationToken: token)
                .SuppressCancellationThrow();

            if (!this || !isActiveAndEnabled)
                return false;

            if (rangeWarning != null)
                rangeWarning.SetActiveFalse();

            if (canceled || token.IsCancellationRequested)
            {
                EndDestroy();
                return false;
            }

            return true;
        }

        internal void SuppressActivationSound()
        {
            _suppressActivationSound = true;
        }

        protected void ShowLight()
        {
            if (skillLight != null) skillLight.enabled = true;
        }

        protected void PlayImpactSound()
        {
            if (ActiveSkillData.impactSound != null)
                ServiceLocator.GetService<IAudioService>()?.PlaySfx(ActiveSkillData.impactSound, group: SfxGroup.EnemyImpact);
        }

        protected void PlayActivationSound(int shot = 0, SfxGroup group = SfxGroup.EnemyLaunch)
        {
            if (_suppressActivationSound)
                return;

            var sounds = ActiveSkillData.additionalLaunchSounds;
            var sound = shot > 0 && sounds != null && shot <= sounds.Length
                ? sounds[shot - 1] : ActiveSkillData.activationSound;
            if (sound != null)
                ServiceLocator.GetService<IAudioService>()?.PlaySfx(sound, group: group);
        }

        private void CheckSkillStatusEffect(IDamageable player)
        {
            if (player is Hitbox hitbox && hitbox.OwnerAgent != null)
            {
                var statusEffect = hitbox.OwnerAgent.GetModule<StatusEffects>();

                if (statusEffect != null)
                {
                    foreach (var effect in ActiveSkillData.onHitEffects)
                    {
                        if (effect.type == StatusEffectType.Slow)
                            statusEffect.ApplySlow(effect.slowAmount, effect.duration);
                        else if(effect.type == StatusEffectType.Stun)
                            statusEffect.ApplyStun(effect.duration);
                    }
                }
            }
        }
        
        protected void ApplySkillHit(IDamageable target, Vector2 direction)
        {
            target.ApplyDamage(new DamageData(ActiveSkillData.skillDamage, direction));
            CheckSkillStatusEffect(target);
        }

        public GameObject GameObject => gameObject;
        public void ResetItem()
        {
            if (skillLight != null) skillLight.enabled = false;
            _castSkillData = null;
            _suppressActivationSound = false;
        }
        
        public virtual void EndDestroy()
        {
            ServiceLocator.GetService<IPoolingService>().Push(this);
        }

        public void SkillAnimation()
        {
            animator.Play(SkillData.skillAnimHash.HashValue);
        }
        
        public void EndSkillAnimation()
        {
            isSkillEnd = true;
        }
    }
}