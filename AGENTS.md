# 저장소 기여 가이드

## 프로젝트 구조

- `Assets/_Members/<이니셜>/`에는 팀원별 게임플레이 스크립트, 씬, 프리팹, 아트 에셋이 있습니다. 기능을 수정할 때는 담당 팀원의 폴더 구조를 따르세요. 예를 들어 KJY는 스크립트를 `01.Scripts/`에, 씬을 `02.Scene/`에 둡니다.
- `Assets/!TevLib/`에는 FeedbackSystem, ModuleSystem, TileAstar 등 공용 모듈이 있습니다. 모듈 간 의존성을 추가하기 전에 해당 모듈의 어셈블리 정의 파일(`.asmdef`)을 확인하세요.
- Unity 에디터 확장 코드는 `Assets/Editor/`에 있습니다. `Assets/Feel/`과 `Assets/NaughtyAttributes/`에는 외부 에셋이 있으며, 패키지 의존성은 `Packages/manifest.json`에서 관리합니다.
- 에셋을 이동하거나 이름을 바꿀 때는 Unity의 **Project** 창을 사용하세요. 에셋과 `.meta` 파일이 함께 이동해야 씬과 프리팹의 참조가 유지됩니다.


```powershell
$unity = "$env:ProgramFiles\Unity\Hub\Editor\6000.3.11f1\Editor\Unity.exe"
& $unity -projectPath .
```

기능을 확인하려면 해당 씬을 열고 **Play**를 누르세요. 실행 파일은 **File → Build Profiles → Build**에서 빌드합니다. 공용 빌드 목록에는 `Assets/Scenes/SampleScene.unity`만 활성화되어 있으므로, 팀원별 씬을 빌드할 때는 활성 프로필의 씬 목록을 확인하세요.

## C# 코드 스타일

들여쓰기는 공백 4칸을 사용하고 중괄호는 별도 줄에 작성하세요. 타입과 메서드 이름은 `PascalCase`, 매개변수와 지역 변수 이름은 `camelCase`를 사용하세요. 필드와 네임스페이스 이름은 해당 모듈의 기존 관례를 따르세요. `MonoBehaviour` 스크립트의 파일명은 클래스명과 일치시킵니다.

## 테스트

Unity Test Framework 테스트는 **Window → General → Test Runner**에서 실행하세요. 명령줄에서 실행하려면 먼저 에디터에서 프로젝트를 닫고, 위에서 설정한 `$unity` 변수를 사용하세요.

```powershell
& $unity -batchmode -projectPath . -runTests -testPlatform EditMode -testResults "$PWD\editmode-results.xml"
```

런타임 테스트는 `-testPlatform PlayMode`로 실행하세요. 결과 XML에서 예상한 테스트 이름과 실행 개수를 확인하세요. `Assets/_Members/KDH/Scripts/Tests/TestEnemyAttackModule.cs`는 씬에서 **Play**를 눌러 동작을 확인하는 컴포넌트입니다. 새 자동화 테스트에는 `ApplyDamage_ReducesHealth`처럼 동작과 기대 결과가 드러나는 이름을 붙이세요.

## 커밋과 풀 리퀘스트

기존 커밋은 짧은 한국어 또는 영어 제목을 사용하며, 일부는 `feat:` 접두사를 붙입니다. `체력 바 감쇠 속도 수정`처럼 제목에 대상과 변경 내용을 명시하세요.

풀 리퀘스트 본문에는 영향을 받는 씬이나 프리팹과 테스트 방법을 적고, 관련 이슈가 있으면 연결하세요. 게임플레이나 UI의 시각적 변화는 스크린샷이나 짧은 영상으로 보여 주세요.

## 개발 규칙
- 사용자의 요청에 조금이라도 애매한 부분이 있다면 3가지의 최선의 방안을 플랜모드의 "질문 패널"로 사용자에게 질문 후
사용자의 검토의 따라 작업을 시작한다. (단, 사용자의 답변이 있기 전까지 작업을 중단하면서 답변이 있기전까지 질문 패널을 계속 띄워놓는다.)

- DOTween 모션의 지속 시간과 이징은 `TweenMotion`에 함께 저장하고, 트윈 생성 시 `dur`, `SetEase` 호출 시 `ease`를 사용하세요.
- 기능을 변경할 때는 같은 역할을 하는 기존 구현과 실제 호출부·프리팹을 먼저 확인하세요. 공통 컴포넌트에 필요한 기능이 빠져 있으면 그 컴포넌트를 확장하고, 기능마다 달라지는 규칙은 호출부에 두세요.
- 기존 스크립트에서 빠르게 기능을 추가 할 수 있는 기능이 있을 때 큰 스크립트가 아니라서 책임을 분리해야한다면 분리하고
아니라면 추가하세요.

### 공격 판정과 감지 컴포넌트

- 범위 공격은 기존 `BaseOverlap` 계열에서 형태에 맞는 감지 컴포넌트를 선택하고, 무기 프리팹에 참조와 대상 레이어·트리거 필터를 연결하세요.
- 무기는 공격 시점에 판정 위치와 크기·각도를 설정하고 `Detect()`를 호출한 뒤, `Result[0]`부터 `Count`개만 처리하세요. 피해량, 시전자 제외, 한 공격에서 같은 대상을 몇 번 맞힐지는 무기가 결정합니다.
- 감지 컴포넌트를 확장할 때는 크기의 기준과 각도의 좌표계·단위를 명시하고, 물리 쿼리와 씬 기즈모에 같은 중심·크기·회전을 사용하세요. 기존 프리팹의 기본 판정과 결과 개수 제한도 확인하세요.

- 생성 및 파괴 부분에서는 PoolingService 기능을 이용하세요