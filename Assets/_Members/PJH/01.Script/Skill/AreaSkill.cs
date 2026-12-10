using System.Collections.Generic;
using System.Threading;
using _Members.KJY._01.Scripts.Agent.Combat;
using _Members.KJY._01.Scripts.Object.Detector;
using _Members.KJY._01.Scripts.Utils;
using Cysharp.Threading.Tasks;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;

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


     

    public override void UseSkill()
        {
            hasApplidHit = false;
            base.UseSkill();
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
