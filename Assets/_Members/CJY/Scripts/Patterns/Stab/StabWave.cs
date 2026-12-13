using System.Collections;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
using _Members.KJY._01.Scripts.Object.Detector;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Stab
{
    // 원형 파동
    public class StabWave : StabPattern
    {
        [SerializeField] private float chargeTime = 1f;
        [SerializeField] private float chargeRadius = 1.5f;
        [SerializeField] private float maxRadius = 10f;
        [SerializeField] private float waveTime = 0.6f;
        [SerializeField] private float thickness = 1.2f;
        [SerializeField] private float damageMulti = 1f;

        [Header("Sound")]
        [SerializeField] private SoundClipSO waveSound;
        [SerializeField] private SoundClipSO chargeSound;

        public override IEnumerator Play()
        {
            Vector2 center = BossPos;

            Boss.RenderCompo.PlayAnim(BossAnim.PATTERN2);
            PatternVisual charge = ShowCircle(center, chargeRadius);
            PlaySfx(chargeSound);
            yield return WaitHit(chargeTime);
            HitVisual(charge);

            PatternVisual wave = ShowCircle(center, 0f);
            PlaySfx(waveSound);
            ResetHits();

            int damage = Damage(damageMulti);
            float t = 0f;
            while (t < waveTime)
            {
                t += Time.deltaTime;
                float radius = Mathf.Lerp(0f, maxRadius, t / waveTime);

                if (wave != null) wave.SetSize(Vector2.one * (radius * 2f));

                BaseOverlap overlap = OverlapCircle(center, radius);
                for (int i = 0; i < overlap.Count; i++)
                {
                    Collider2D hit = overlap.Result[i];
                    float dist = Vector2.Distance(center, hit.transform.position);
                    if (dist >= radius - thickness && FirstHit(hit)) ApplyDamage(hit, damage);
                }

                yield return null;
            }

            HitVisual(wave);
        }
    }
}
