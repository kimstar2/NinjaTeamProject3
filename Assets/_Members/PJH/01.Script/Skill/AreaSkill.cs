using System.Collections;
using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Triggers;
using MoreMountains.Feedbacks;
using UnityEngine;
using DG.Tweening;

namespace _Members.PJH._01.Script.Skill
{
    public class AreaSkill : AbstractSkill
    {
        
        [SerializeField] private BaseOverlap hitArea;
        [SerializeField] private MMF_Player impactFeedback;
        
        private readonly HashSet<Collider2D> hitCollider = new HashSet<Collider2D>();
        private CancellationTokenSource _cts;
        private bool _isAttacking;
        private bool hasApplidHit;

        private RangeWarning rangeWarning;


        protected override void Awake()
        {
            base.Awake();
            rangeWarning = GetComponentInChildren<RangeWarning>();

        }


        public override void UseSkill()
        {
            hasApplidHit = false;
            StartCoroutine(CastAfterWarning());
        }

        public void ApplyAreaHit()
        {
            if (hasApplidHit) return;
            _isAttacking = true;
            hasApplidHit = true; // 빗나가도 이번 시전의 판정은 끝

            _cts?.KillToken();
            _cts = new CancellationTokenSource();
            HitAsync(_cts.Token).Forget();

            // 빗나가도 낙뢰나 충격파의 충격 연출은 재생
            if (impactFeedback != null)
                impactFeedback.PlayFeedbacks();
        }

        private async UniTask HitAsync(CancellationToken ct)
        {
            hitCollider.Clear();
            while (_isAttacking)
            {
                hitArea.Detect();

                for (int i = 0; i < hitArea.Count; i++)
                {
                    if (hitArea.Result[i].TryGetComponent<IDamageable>(out var player))
                    {
                        if (!hitCollider.Add(hitArea.Result[i])) continue;
                        Vector2 dir = (hitArea.Result[i].transform.position - transform.position).normalized;
                        player.ApplyDamage(new DamageData(SkillData.skillDamage,dir));
                        CheckSkillStatusEffect(player);
                    }
                }
                await UniTask.NextFrame(ct); 
            }
        }

        private void CheckSkillStatusEffect(IDamageable player)
        {
            if (player is Hitbox hitbox && hitbox.OwnerAgent != null)
            {
                var statusEffect = hitbox.OwnerAgent.GetModule<StatusEffects>();

                if (statusEffect != null)
                {
                    foreach (var effect in SkillData.onHitEffects)
                    {
                        if (effect.type == StatusEffectType.Slow)
                            statusEffect.ApplySlow(effect.slowAmount, effect.duration);
                    }
                }
            }
        }


        private IEnumerator CastAfterWarning()
        {
            float duration = SkillData.castTime;


            if (duration > 0f)
            {
                ShowRangeWarning();
                
                if(rangeWarning != null)
                    rangeWarning.PlayColor(BaseColor, MaxColor, SkillData.castTime);
                
                yield return new WaitForSeconds(SkillData.castTime);
            }
            
            if(rangeWarning != null)
                rangeWarning.SetActiveFalse();
            
            base.UseSkill();
            
               
        }
        
        
        private void ShowRangeWarning()
        {
            if (rangeWarning == null ||
                !rangeWarning.TryGetComponent<SpriteRenderer>(out var renderer) ||
                renderer.sprite == null)
                return;

            Transform warning = rangeWarning.transform;
            Vector3 spriteSize = renderer.sprite.bounds.size;
            Vector3 parentScale = warning.parent.lossyScale;
            float diameter = SkillData.maxRadius * 2f;

            renderer.color = BaseColor;
            warning.position = hitArea.TargetTransform.position;
            warning.localScale = new Vector3(
                diameter / (spriteSize.x * Mathf.Abs(parentScale.x)),
                diameter / (spriteSize.y * Mathf.Abs(parentScale.y)),
                1f);

            rangeWarning.SetActiveTrue();
        }

        
        
        private void StopDamage()
        {
            _isAttacking = false;
        }
    }
}
