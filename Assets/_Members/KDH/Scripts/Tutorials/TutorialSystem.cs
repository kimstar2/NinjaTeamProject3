using _Members.KJY._01.Scripts.Agent.Combat;
using Cysharp.Threading.Tasks;
using Febucci.UI;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Systems.Tutorial
{
    public class TutorialSystem :MonoBehaviour
    {
        [Header("Objects For TutorialSystem")]
        [SerializeField] private GameObject[] blocks;
        [SerializeField] private HealthCompo playerHealth;
        [SerializeField] private HealthCompo[] enemyHealthCompos;

        [SerializeField] private TextAnimator_TMP textAnimator;
        [SerializeField] private TypewriterByCharacter tutorialText;
        private CancellationTokenSource _session;

        private void Start()
        {
            _session = new CancellationTokenSource();
            RunTutorial(_session.Token).Forget();
        }

        private void OnDisable()
        {
            _session?.Cancel();
            _session?.Dispose();
            _session = null;
        }

        private async UniTask RecoverHealth(CancellationToken token)
        {
            while (!await UniTask.WaitForSeconds(1f, cancellationToken: token).SuppressCancellationThrow())
                playerHealth.TakeHeal(1000);
        }

        private async UniTask RunTutorial(CancellationToken token)
        {
            try
            {
                textAnimator.DefaultAppearancesTags = Array.Empty<string>();
                RecoverHealth(token).Forget();
                await Explain("<color=#81F5E7>WASD</color>로 이동하고 마우스로 조준하세요.", token);
                await Explain("<color=#81F5E7>왼쪽 클릭</color>으로 공격하세요.\n공격을 이어 가면 강해지고, 멈추면 체력이 줄어듭니다.", token);
                await Explain("<color=#81F5E7>Shift</color>는 이동 방향으로, <color=#81F5E7>오른쪽 클릭</color>은 커서 방향으로 대시합니다.", token);
                await Explain("<color=#81F5E7>1</color> 주먹     <color=#81F5E7>2</color> 단검     <color=#81F5E7>3</color> 레이저\n레이저는 왼쪽 버튼을 누르고 있다가 놓으면 발사됩니다.", token);

                blocks[0].SetActive(false);
                await Explain("엘리트를 쓰러뜨리면 <color=#81F5E7>영혼</color>이 잠시 남습니다.\n<color=#81F5E7>1</color>로 주먹을 고르고 영혼을 쳐서 스킬을 강탈하세요.", token);
                blocks[1].SetActive(false);
                tutorialText.ShowText("앞의 두 적을 처치하세요.\n<color=#81F5E7>첫 영혼</color>을 주먹으로 쳐서 남은 적에게 스킬을 써 보세요.");
                await UniTask.WaitUntil(() => enemyHealthCompos[0].IsDead && enemyHealthCompos[1].IsDead,
                    cancellationToken: token);

                blocks[2].SetActive(false);
                blocks[3].SetActive(false);
                tutorialText.ShowText("훈련 완료!\n<color=#81F5E7>엘리베이터</color>에 올라타면 실전이 시작됩니다.");
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        }

        private async UniTask Explain(string message, CancellationToken token)
        {
            tutorialText.ShowText(message + "\n<size=70%><color=#AEC4D1>왼쪽 클릭으로 계속</color></size>");
            await UniTask.WaitForSeconds(0.5f, cancellationToken: token);
            await UniTask.WaitUntil(() => Time.timeScale > 0f && Time.deltaTime > 0f &&
                Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame,
                cancellationToken: token);
        }
    }
}
