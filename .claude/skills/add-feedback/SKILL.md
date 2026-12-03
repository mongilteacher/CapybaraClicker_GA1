---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트(<이름>Feedback.cs)를 Assets/01_Script/Ingame/Feedback/에 추가할 때 쓴다. 예 - 피드백 추가, 타격 시 화면 흔들기, 대미지 숫자 띄우기.
---

# add-feedback

IFeedback을 구현하는 새 피드백 컴포넌트를 하나 추가한다. 만드는 파일은 `<이름>Feedback.cs` 하나뿐이다.

## 먼저 읽을 것

- `CLAUDE.md` (코드 규칙, 용어, 커밋 검사)
- `Assets/01_Script/Ingame/Feedback/IFeedback.cs`, `FeedbackContainer.cs`
- 같은 폴더의 기존 피드백(`ScaleFeedback`, `FlashFeedback`, `SoundFeedback` 등)
- `Assets/01_Script/Ingame/Click/ClickInfo.cs` (`Damage`, `HitPosition`, `ClickType`)

## 작업 순서

1. 재생 메서드 `Play(ClickInfo clickInfo)`의 매개변수와, 새 연출에 필요한 참조·조절값을 확인한다.
2. Capybara, FeedbackContainer, IFeedback, GameManager나 기존 피드백을 바꿔야 하면 **파일을 만들기 전에 멈추고** 이유를 알린다.
3. `Assets/01_Script/Ingame/Feedback/`에 `<이름>Feedback.cs` 하나만 만든다.
4. 서식 검사를 돌린다.
   ```
   dotnet format whitespace Tools/Lint/Lint.csproj --verify-no-changes --include <파일>
   dotnet format style Tools/Lint/Lint.csproj --verify-no-changes --severity warn --include <파일>
   ```
   Unity CLI가 연결돼 있으면 다시 컴파일해 Console에 오류가 없는지 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.

## 구현 규칙

- `MonoBehaviour, IFeedback`을 구현하고, 클래스 위에 한국어 한 줄 주석, `Play` 안에는 단계마다 한 줄 주석을 단다(CLAUDE.md 코드 규칙).
- `Play`는 연출만 한다. 골드나 게임 데이터를 바꾸지 않고, 다른 피드백·Capybara·GameManager를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private _camelCase` 필드로 두고, 고정된 참조는 `Awake`에서 한 번 찾는다.
- 같은 대상에 Tween을 다시 시작하면 이전 Tween을 `DOKill()`로 끊고 기준값(원래 크기·색·위치)에서 시작한다. 기준값은 `Awake`에서 저장해 둔다.
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Debug.LogError`로 알리거나 `[RequireComponent]`를 쓴다.
- 씬과 프리팹은 건드리지 않는다. `.meta`는 Unity가 만든다.

## 보고할 것

- 새 파일과 기존 파일 변경 여부
- 서식 검사 결과와 Console 확인 여부(미확인이면 그대로 적는다)
- 붙일 오브젝트, 연결할 Inspector 칸, Play에서 볼 동작
