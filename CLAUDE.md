# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다. Unity `6000.3.22f1`과 URP 2D Renderer를 기준으로 하며, 씬은 `Assets/00_Scene/GameScene.unity` 하나다. UI 프리팹의 Canvas Scaler 기준 해상도도 1080×2400이다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | `Capybara` |
| 오리의 자동 공격 | `AutoClicker` |
| 골드·젬 | `CurrencyType.Gold`, `CurrencyType.Gem` |
| 재화 | `Currency` |
| 클릭 파워·자동 파워 | `ClickPower`, `AutoPower` |
| 업그레이드 | `UpgradeType`, `UpgradeSpec` |
| 계정 | `Account`, `PlayerId` |
| 출석 | `AttendanceManager` |

## 파일 자리

- 새 에셋은 `Assets` 아래의 기존 번호 폴더(`00_Scene` ~ `07_Data`)에 둔다. 스크립트는 `Assets/01_Script`, 기획 값은 `Assets/07_Data`에 둔다.
- 프리팹은 `Assets/02_Prefab`의 `Ingame`(Stage, Capybara, Duck, DamageFloater)과 `UI`(HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup)로 나눈다.
- `Assets/04_Animation`의 클립과 Animator Controller는 요청 없이 고치지 않는다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않는다. 단, `Tools/Lint/Lint.csproj`는 커밋 검사용으로 직접 관리하는 파일이다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor에서 하고, `.meta` 파일은 에셋과 함께 관리한다.

## 씬 구조 (GameScene)

- Hierarchy는 `--- Manager ---`, `--- Click ---`, `--- Game ---`, `--- UI ---` 네 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다.
- `Main Camera`와 `Global Light 2D`는 묶음 밖(루트)에, `BGM`은 `--- Manager ---` 아래에, `EventSystem`(InputSystemUIInputModule 포함)은 `--- UI ---` 아래에 있다. HUD 프리팹도 `--- UI ---` 아래에 있다.
- `--- Game ---` 아래에 Stage, Capybara, Duck 프리팹이 있다. Capybara는 루트에 Box Collider 2D, 자식 `Visual`에 Sprite Renderer와 Animator가 있다.

## 인게임 구조

클릭 한 번이 골드와 연출로 이어지는 흐름이다. 코드는 `Assets/01_Script/Ingame`에 둔다.

```
Clicker / AutoClicker ─ Hit(damage, position, ClickType) ─▶ Capybara
                                                              ├─ GameManager.AddGold(damage)
                                                              └─ FeedbackContainer.PlayAll(ClickInfo) ─▶ IFeedback들
```

- **입력 → 카피바라**: `Clicker`는 손을 뗀 위치의 콜라이더가 `Capybara`면 `GameManager.ClickPower`로 `Hit`을 부른다(`ClickType.Manual`). `AutoClicker`는 간격마다 `GameManager.AutoPower`로 `Hit`을 부른다(`ClickType.Auto`).
- **`Capybara.Hit`**: `ClickInfo`를 만들고 → 골드를 올리고 → `FeedbackContainer.PlayAll`로 피드백을 재생한다. 연출 코드를 `Capybara`에 직접 넣지 않는다.
- **`ClickInfo`**: 대미지·맞은 위치·`ClickType`을 담은 읽기 전용 구조체. 피드백에는 이것 하나만 넘긴다.
- **피드백**: `IFeedback.Play(ClickInfo)`를 구현한 컴포넌트를 `Capybara` 자식에 붙이면 `FeedbackContainer`가 `Awake`에서 모아 한꺼번에 재생한다. 새 피드백은 `add-feedback` 스킬로 `Ingame/Feedback`에 추가하고, 기존 코드는 고치지 않는다.
  - 현재: `ScaleFeedback`, `FlashFeedback`, `SoundFeedback`, `CameraShakeFeedback`, `DamageFloaterFeedback`, `EffectFeedback`
- **재화**: `GameManager`(`SingletonBehaviour<GameManager>`)가 클릭 파워·자동 파워·골드·젬을 가진다. 값이 바뀌면 `OnCurrencyChanged`로 알리고, UI(`UI_Currency` 등)가 구독해 갱신한다.
- **오브젝트 생성·반납**: 자주 만들고 없애는 프리팹(`DamageFloater`, 파티클 이펙트)은 `Instantiate`·`Destroy` 대신 `Core/ObjectFactory`(`Create`, `Release`, LeanPool 사용)로 꺼내고 돌려보낸다.
- **트윈**: 연출은 DOTween을 쓰고, 재사용되는 오브젝트는 `OnDisable`이나 재생 직전에 이전 트윈을 끊는다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMeshPro를 사용한다. 기본 TMP 글꼴 대신 `Assets/06_Font`의 `LilitaOne SDF`와 `ONE-Mobile-POP SDF` 에셋을 쓰고, 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다(Player Settings의 Active Input Handling이 Input System 전용). 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/Settings/InputSystem_Actions.inputactions`다. uGUI의 EventSystem에는 InputSystemUIInputModule을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·메서드·프로퍼티·이벤트 | PascalCase | `Capybara`, `Hit`, `ClickPower` |
| private 필드 | _camelCase | `_clickPower` |
| 매개변수·지역 변수 | camelCase | `damage` |
| const·static readonly | PascalCase | `MaxLevel` |
| 인터페이스 | I + PascalCase | `IFeedback` |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드를 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.
- 함수를 나눌 때 과도하게 추상화하지 않는다. 다른 곳에서 다시 쓰지 않는 코드는 1~2단계 깊이까지만 나눈다(예: `Update` → `HandleClick`).
- 싱글톤은 `static _instance`와 `Awake` 검사를 클래스마다 직접 쓰지 않고, `Assets/01_Script/Core/SingletonBehaviour.cs`의 `SingletonBehaviour<T>`를 상속한다(예: `public class GameManager : SingletonBehaviour<GameManager>`). `Awake`·`OnDestroy`가 필요하면 `protected override`로 쓰고 먼저 `base.Awake()`·`base.OnDestroy()`를 호출한다.
- 매니저는 UI를 몰라야 한다. 매니저 코드에서 UI 클래스나 `TMPro`·`UnityEngine.UI`를 참조하지 않는다. 데이터가 바뀌면 매니저는 `event Action`(예: `GameManager.OnCurrencyChanged`)으로 알리기만 하고, UI가 그 이벤트를 구독해 스스로 갱신한다(옵저버 패턴). UI는 `Start`에서 구독하고 `OnDestroy`에서 해제한다.

## 커밋 검사

Husky.Net(`dotnet-tools.json`) 훅이 커밋마다 실행된다. 클론 후 한 번 다음을 실행해야 훅이 켜진다.

```
dotnet tool restore
dotnet husky install
```

- **pre-commit**: 스테이징된 `Assets/01_Script/**/*.cs`만 `Tools/Lint/Lint.csproj` + `.editorconfig` 규칙으로 검사한다(`.husky/task-runner.json`). 공백·들여쓰기·중괄호, 접근 한정자 누락(IDE0040), 이름 규칙(IDE1006)을 어기면 커밋이 막힌다. 커밋 전에 직접 돌려 보려면:
  ```
  dotnet format whitespace Tools/Lint/Lint.csproj --verify-no-changes --include <파일>
  dotnet format style Tools/Lint/Lint.csproj --verify-no-changes --severity warn --include <파일>
  ```
- **commit-msg**: 첫 줄이 `type: 설명` 형식이어야 한다. type은 `feat`(기능 추가), `fix`(버그 수정), `refactor`(동작 유지·구조 변경), `asset`(그림·소리·폰트), `docs`(문서), `test`(테스트), `chore`(설정·패키지 등 그 밖의 작업).
- `.husky/` 파일은 `.gitattributes`로 LF 줄바꿈을 유지한다.

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인한다.
- 기능 개발은 별도 브랜치를 만들지 않고 모두 `main`에서 진행한다.
- 커밋·푸시할 때 변경사항이 많으면 한 번에 묶지 않고, 의미 있는 작업 단위(기능, 수정, 리팩터링 등)로 나눠 커밋한다. 요청과 무관한 변경은 커밋에 넣지 않는다.
