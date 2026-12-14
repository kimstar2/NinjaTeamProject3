using _Members.KJY._01.Scripts.Agent.Combat;
using _TevLib.ServiceLocatorSystem;
using _TevLib.ServiceLocatorSystem.AudioService;
using _TevLib.SoundSystem.Runtime;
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
        [SerializeField] private SoundClipSO bgm;
        [SerializeField] private GameObject[] blocks;
        [SerializeField] private HealthCompo playerHealth;
        [SerializeField] private HealthCompo[] enemyHealthCompos;

        [SerializeField] private TextAnimator_TMP textAnimator;
        [SerializeField] private TypewriterByCharacter tutorialText;
        private CancellationTokenSource tokenSource;
        private bool isTutorialStopped;

        private void Awake()
        {
            tokenSource = new CancellationTokenSource();
        }

        private void Start()
        {
            InfinityHealth().Forget();
            RunTutorial(tokenSource.Token).Forget();

            ServiceLocator.GetService<IAudioService>().PlayBgm(bgm);
        }

        private async UniTaskVoid InfinityHealth()
        {
            while (true)
            {
                await UniTask.WaitForSeconds(1f);
                playerHealth.TakeHeal(1000);
            }
        }

        private async UniTaskVoid RunTutorial(CancellationToken token)
        {
            try
            {
                textAnimator.DefaultAppearancesTags = Array.Empty<string>();

                tutorialText.ShowText("반갑습니다, 플레이어님");
                await WaitForClick(1000, token);

                tutorialText.ShowText("지금부터 튜토리얼을 시작합니다.");
                await WaitForClick(2500, token);

                tutorialText.ShowText("마우스 좌클릭으로 공격할 수 있습니다.");
                await WaitForClick(2250, token);

                tutorialText.ShowText("쉬프트, 마우스 우클릭으로 대쉬할 수 있습니다.");
                await WaitForClick(2250, token);

                tutorialText.ShowText("키보드 1, 2, 3으로 무기를 교체할 수 있습니다.");
                await WaitForClick(2750, token);

                tutorialText.ShowText("총은 마우스를 <rainb>꾹</rainb> 누르고 손에서 마우스를 때면 공격할 수 있습니다.");
                await WaitForClick(2750, token);

                tutorialText.ShowText("공격하면 스텟이 증가하고 멈추면 체력이 깎입니다.");
                blocks[0].gameObject.SetActive(false);
                await WaitForClick(1650, token);

                tutorialText.ShowText("앞에 있는 적을 처치하세요.");
                blocks[1].gameObject.SetActive(false);
                await WaitForDeadEnemy(token);

                tutorialText.ShowText("적은 죽으면 시체를 남깁니다.");
                await WaitForClick(1500, token);

                tutorialText.ShowText("<rainb>주먹</rainb>으로 시체를 공격하면 적의 스킬을 사용할 수 있습니다.");
                blocks[2].gameObject.SetActive(false);
                await WaitForClick(2000, token);

                tutorialText.ShowText("적 마다 시체의 능력이 달라집니다.");
                blocks[3].gameObject.SetActive(false);
                await WaitForClick(2250, token);

                if (token.IsCancellationRequested || tutorialText == null) return;

                tutorialText.ShowText("엘리베이터를 탑승해 다음 스테이지로 이동하세요.");

                tutorialText.ShowText("이상으로 튜토리얼을 종료합니다, <rainb>행운을 빕니다~</rainb>");
                await WaitForClick(2250, token);
            }
            catch (OperationCanceledException)
            {

            }
        }

        private async UniTask WaitForClick(int waitTime, CancellationToken token)
        {
            await UniTask.Delay(waitTime, cancellationToken: token); // 이거 조심
            await UniTask.WaitUntil(
                () => Pointer.current != null && Pointer.current.press.wasPressedThisFrame,
                cancellationToken: token);
        }

        private async UniTask WaitForDeadEnemy(CancellationToken token)
        {
            await UniTask.WaitUntil(() => enemyHealthCompos[0].IsDead && enemyHealthCompos[1].IsDead, cancellationToken: token);
        }
    }
}