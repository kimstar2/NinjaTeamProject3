using System.Collections;
using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Utils;
using _TevLib.ServiceLocatorSystem.AudioService;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Triggers;
using MoreMountains.Feedbacks;
using UnityEngine;
using DG.Tweening;

namespace _Members.PJH._01.Script.Skill
{
    public class AreaSkill : AbstractSkill
    {
            
        [SerializeField, Min(0f)] private float effectRadius;
        private Vector3 _prefabScale;

        [SerializeField] private float radiusProgress;
        
        [SerializeField] private BaseOverlap hitArea;
        [SerializeField] private MMF_Player impactFeedback;
        
        private readonly HashSet<Collider2D> hitCollider = new HashSet<Collider2D>();
        private CancellationTokenSource _cts;
        private bool _isAttacking;
        private bool hasApplidHit;


        protected override void Awake()
        {
            base.Awake();
            _prefabScale = transform.localScale;
        }

        protected override void SetWarningShape(Transform warning, Vector2 spriteSize)
        {
            Vector3 parentScale = warning.parent.lossyScale;
            float diameter = SkillData.maxRadius * 2f;

            warning.position = hitArea.TargetTransform.position;
            warning.localScale = new Vector3(
                diameter / (spriteSize.x * Mathf.Abs(parentScale.x)),
                diameter / (spriteSize.y * Mathf.Abs(parentScale.y)),
                1f);
        }

        public override void UseSkill()
        {
            UseSkillAsync(destroyCancellationToken).Forget();
        }


        private void FitEffectToRadius()
        {
            if (effectRadius <= 0f) return;
            
            float ratio = Mathf.Max(0.0001f, SkillData.maxRadius / effectRadius);
            
            transform.localScale = new Vector3(_prefabScale.x * ratio, _prefabScale.y * ratio, _prefabScale.z);
        }

        public override async UniTask UseSkillAsync(CancellationToken token)
        {
            hasApplidHit = false;
            FitEffectToRadius();

            if (!await CastAfterWarning(token))
                return;

            await base.UseSkillAsync(token);
        }

        public void ApplyAreaHit()
        {
            if (hasApplidHit) return;
            _isAttacking = true;
            hasApplidHit = true; // 빗나가도 이번 시전의 판정은 끝

            ShowLight();
            PlayActivationSound(group: SfxGroup.EnemyImpact);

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
                if (hitArea is CircleOverlap circle)
                {
                    float radius = SkillData.maxRadius * Mathf.Clamp01(radiusProgress);
                    circle.SetRadius(radius);
                }
                
                hitArea.Detect();

                for (int i = 0; i < hitArea.Count; i++)
                {
                    if (hitArea.Result[i].TryGetComponent<IDamageable>(out var player))
                    {
                        if (!hitCollider.Add(hitArea.Result[i])) continue;
                        Vector2 dir = (hitArea.Result[i].transform.position - transform.position).normalized;
                        ApplySkillHit(player, dir);
                    }
                }
                await UniTask.NextFrame(ct); 
            }
        }

        

        
        
        
   

        
        
        private void StopDamage()
        {
            _isAttacking = false;
        }
    }
}