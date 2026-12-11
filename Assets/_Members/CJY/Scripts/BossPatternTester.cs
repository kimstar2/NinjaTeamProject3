using _Members.CJY.Scripts.Patterns;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Members.CJY.Scripts
{
    // 임시 패턴 테스트용 : 숫자키 0(평타), 1~4(패턴), Esc(중지) (AI사용)
    public class BossPatternTester : MonoBehaviour
    {
        [SerializeField] private Boss boss;
        [SerializeField] private BossPattern attack;
        [SerializeField] private BossPattern[] patterns = new BossPattern[4];
        [Tooltip("테스트 중 BT가 끼어들지 않도록 끔")]
        [SerializeField] private bool disableBT = true;
        [SerializeField] private bool showGuide = true;

        private static readonly Key[] PatternKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

        private void Start()
        {
            if (boss == null) boss = GetComponent<Boss>();

            if (attack != null) attack.Init(boss);
            foreach (BossPattern pattern in patterns)
            {
                if (pattern != null) pattern.Init(boss);
            }

            if (disableBT && boss.TryGetComponent(out BehaviorGraphAgent bt)) bt.enabled = false;
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null || boss == null || boss.IsDead) return;

            if (kb.escapeKey.wasPressedThisFrame)
            {
                boss.StopPattern();
                return;
            }

            if (kb.digit0Key.wasPressedThisFrame) Play(attack);

            for (int i = 0; i < PatternKeys.Length && i < patterns.Length; i++)
            {
                if (kb[PatternKeys[i]].wasPressedThisFrame) Play(patterns[i]);
            }
        }

        private void Play(BossPattern pattern)
        {
            if (pattern == null) return;

            if (boss.Target == null)
            {
                Debug.LogWarning($"[BossPatternTester] 타겟 없음 : DetectRange 안으로 들어가세요 ({pattern.GetType().Name})");
                return;
            }

            boss.PlayPattern(pattern);
        }

        private void OnGUI()
        {
            if (!showGuide || boss == null) return;

            string playing = boss.IsPatternPlaying ? "재생 중" : "대기";
            string target = boss.Target != null ? boss.Target.name : "없음";
            GUI.Label(new Rect(10, 10, 400, 80),
                $"0: 평타  1~4: 패턴  Esc: 중지\n상태: {playing}  타겟: {target}");
        }
    }
}
