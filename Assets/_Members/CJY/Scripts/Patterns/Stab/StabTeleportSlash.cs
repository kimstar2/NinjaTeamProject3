using System.Collections;
using _Members.CJY.Scripts.Visual;
using _TevLib.SoundSystem.Runtime;
using UnityEngine;

namespace _Members.CJY.Scripts.Patterns.Stab
{
    // 2p: 텔레포트 검기
    public class StabTeleportSlash : StabPattern
    {
        [SerializeField] private int slashCount = 3;
        [SerializeField] private float edgeMargin = 1f;
        [SerializeField] private float windup = 0.5f;
        [SerializeField] private float slashSpeed = 16f;
        [SerializeField] private float slashDistance = 25f;
        [SerializeField] private Vector2 slashSize = new(1f, 3f);
        [SerializeField] private float interval = 0.3f;
        [SerializeField] private float damageMulti = 1f;

        [Header("Sound")]
        [SerializeField] private SoundClipSO slashSound;
        [SerializeField] private SoundClipSO teleportSound;

        private Vector2 _returnPos;
        private bool _teleported;

        public override IEnumerator Play()
        {
            Transform target = Target;
            Camera cam = Camera.main;
            if (target == null || cam == null) yield break;

            _returnPos = BossPos;
            _teleported = true;

            for (int i = 0; i < slashCount; i++)
            {
                if (target == null) break;

                Teleport(EdgePoint(cam));
                PlaySfx(teleportSound);
                Boss.RenderCompo.Flip(target.position);
                Boss.RenderCompo.PlayAnim(BossAnim.PATTERN4);

                yield return WaitHit(windup);
                if (target == null) break;

                Vector2 start = BossPos;
                Vector2 toTarget = (Vector2)target.position - start;
                Vector2 dir = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized : Vector2.right;

                Boss.RenderCompo.Flip(target.position);
                yield return SlashRoutine(start, dir, Angle(dir));
                yield return new WaitForSeconds(interval);
            }

            ReturnBack();
        }

        protected override void OnCancel()
        {
            ReturnBack();
        }

        private IEnumerator SlashRoutine(Vector2 start, Vector2 dir, float angle)
        {
            PatternVisual visual = ShowBox(start, slashSize, angle);
            PlaySfx(slashSound);
            ResetHits();

            int damage = Damage(damageMulti);
            float moved = 0f;
            while (moved < slashDistance)
            {
                moved += slashSpeed * Time.deltaTime;
                Vector2 center = start + dir * moved;

                if (visual != null) visual.SetCenter(center);
                HitOnce(OverlapBox(center, slashSize, angle), damage);

                yield return null;
            }

            HitVisual(visual);
        }

        private Vector2 EdgePoint(Camera cam)
        {
            Vector2 min = cam.ViewportToWorldPoint(Vector3.zero);
            Vector2 max = cam.ViewportToWorldPoint(Vector3.one);
            min -= Vector2.one * edgeMargin;
            max += Vector2.one * edgeMargin;

            return Random.Range(0, 4) switch
            {
                0 => new Vector2(min.x, Random.Range(min.y, max.y)),
                1 => new Vector2(max.x, Random.Range(min.y, max.y)),
                2 => new Vector2(Random.Range(min.x, max.x), min.y),
                _ => new Vector2(Random.Range(min.x, max.x), max.y)
            };
        }

        private void ReturnBack()
        {
            if (!_teleported) return;

            _teleported = false;
            Teleport(_returnPos);
        }
    }
}
