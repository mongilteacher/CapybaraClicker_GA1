---
name: tdd-refactor
description: tdd-green으로 테스트를 통과시킨 뒤, 테스트가 통과하는 상태를 지키면서 이번 이슈에서 만들거나 바꾼 코드의 구조를 고친다(중복, 이름, 단일 책임, 불필요한 복잡도, 규칙 위반). 고칠 목록은 사람이 승인한다. 새 기능을 넣거나 테스트 파일을 고치지 않는다. 예 - /tdd-refactor 1, 이슈 2 코드 정리하기.
argument-hint: "[기능] <이슈 번호>"
---

# tdd-refactor

테스트가 통과하는 상태를 지키면서 **코드 구조만** 고친다(TDD의 Refactor). 동작은 그대로 두고, 한 번에 하나씩 고치며, 고칠 때마다 테스트를 모두 돌린다.

입력: `$ARGUMENTS`

```
0. 입력 확인 ─ 1. 규칙 읽기 ─ 2. 테스트가 모두 통과하는지 확인 ─ 3. 이번 이슈의 파일 찾기
─ 4. 다섯 가지로 점검 ─ 5. ⏸ 고칠 목록 승인 ─┬─ 6. 하나 고치고 테스트 모두 돌리기
                                             ├─ 7. 깨지면 바로 되돌리고 다른 방법
                                             └─ (다음 항목) ─▶ 8. 전과 후 알리기
```

## 지킬 원칙

- **동작을 바꾸지 않는다.** 새 기능, 새 검사, 새 분기, 새 예외를 넣지 않는다. 예외 타입과 메시지 내용(일차, 금액, 개수)도 그대로 둔다. 테스트에 없는 동작도 바꾸지 않는다(테스트가 못 잡는 회귀가 생긴다).
- **테스트 파일을 고치지 않는다.** `Assets/01_Script/Tests/` 아래는 읽기만 한다. 테스트를 고쳐야만 할 수 있는 리팩터링(테스트가 부르는 public 이름·매개변수·반환 타입 바꾸기)은 하지 않는다. `issue-{N}.md`의 시그니처가 곧 테스트가 부르는 약속이다.
- **이번 이슈에서 바뀐 파일 밖은 고치지 않는다.** 다른 파일에 같은 문제가 보여도 고치지 않고 마지막에 알리기만 한다.
- **씬, 프리팹, 에셋(`.unity`, `.prefab`, `.asset`)은 고치지 않는다.** 그래서 아래 이름은 바꾸지 않는다. 바꾸면 씬·프리팹·에셋에 저장된 연결이 끊어진다.
  - MonoBehaviour·ScriptableObject의 클래스 이름과 파일 이름 (스크립트 연결)
  - `[SerializeField]` 필드 이름 (인스펙터에 넣은 값)
  - `[CreateAssetMenu]`의 `fileName`·`menuName`
- **한 번에 하나씩** 고친다. 여러 항목을 한꺼번에 고치면 테스트가 깨졌을 때 무엇 때문인지 알 수 없다.
- **고칠 목록은 사람이 승인한다.** 목록을 보여 준 뒤 멈추고 답을 기다린다. 사람이 빼라고 한 항목은 고치지 않는다.
- 커밋·푸시는 사람이 요청할 때만 한다.

## 0. 입력 확인

- `$ARGUMENTS`가 숫자 하나면 이슈 번호다. 기능은 `docs/features/` 아래 폴더로 정한다. 폴더가 하나면 그 기능, 여럿이면 `issue-{N}.md`가 있는 폴더를 보여 주고 묻는다. `{기능} {번호}`로 오면 그대로 쓴다.
- `docs/features/{기능}/issue-{N}.md`가 없거나 `## 테스트 시나리오`에 `- [ ]`가 남아 있으면, 아직 Green이 끝나지 않았다고 알리고 `/tdd-green {N}`을 먼저 하라고 한 뒤 멈춘다.

## 1. 규칙 읽기

- `CLAUDE.md`: 코드 규칙(이름, 들여쓰기, 중괄호, 접근 한정자, `[SerializeField] private`, 한국어 주석, 함수 나누기 1~2단계, `SingletonBehaviour<T>`, 매니저는 UI를 모름)
- `.claude/rules/`의 규칙 파일: 고칠 파일이 `Assets/01_Script/Outgame` 또는 `Assets/01_Script/UI` 아래면 `outgame.md`(계층, 참조 방향, 구성 요소), `Assets/01_Script/Ingame` 아래면 `ingame.md`
- `docs/features/{기능}/issue-{N}.md`: 시그니처(바꾸면 안 되는 public 약속)와 「정하면서 내린 판단」(일부러 그렇게 한 것)

## 2. 테스트가 모두 통과하는지 확인

리팩터링은 **초록에서 시작**한다. Unity Editor가 이 프로젝트를 열고 있어야 한다. 명령은 Git Bash에서 돌린다(PATH에 없으면 `export PATH="$PATH:$HOME/AppData/Local/Unity/bin"`).

**돌리는 방법** (6단계에서도 똑같이 쓴다)

1. 컴파일: `unity recompile --json`. 파일을 고친 직후에는 응답이 늦을 수 있으니 결과가 올 때까지 몇 번 다시 시도한다. `"compilationFailed": true`이면 오류 줄(`"raw"`)을 읽는다.
2. 실행: `unity command test run --mode editor --async-tests`, 그다음 `unity command test status --detail summary`를 끝날 때까지 몇 초 간격으로 묻는다.
3. 결과: `$HOME/AppData/LocalLow/DefaultCompany/CapybaraClicker_GA1/TestResults.xml`(수정 시각이 방금인지 먼저 확인)에서 읽는다.

   ```bash
   python - "$HOME/AppData/LocalLow/DefaultCompany/CapybaraClicker_GA1/TestResults.xml" <<'EOF'
   import sys, xml.etree.ElementTree as ET
   root = ET.parse(sys.argv[1]).getroot()
   print("total", root.get("total"), "passed", root.get("passed"), "failed", root.get("failed"))
   for case in root.iter("test-case"):
       if case.get("result") != "Passed":
           message = case.find("failure/message")
           print("-", case.get("fullname"), "::", (message.text or "").strip().replace("\n", " | ")[:200])
   EOF
   ```

- 모두 통과하면 통과 개수를 적어 두고(8단계의 「전」) 3단계로 간다.
- 하나라도 실패하면 **리팩터링을 시작하지 않는다.** 실패한 테스트와 메시지를 알리고, 먼저 `/tdd-green {N}`으로 고치라고 한 뒤 멈춘다.

## 3. 이번 이슈의 파일 찾기

1. **아직 커밋하지 않은 변경**: `git status --short`와 `git diff --stat`(스테이징된 것은 `git diff --cached --stat`)으로 찾는다.
2. **이미 커밋한 변경**: 작업 트리가 깨끗하거나 이슈의 일부가 이미 커밋됐으면 `git log --oneline`에서 이 이슈의 커밋을 찾는다. `issue-{N}.md`를 처음 더한 커밋부터 지금까지 가운데 이 이슈의 일(시그니처·stub·구현·UI)을 한 커밋이며, `git show --stat <커밋>`으로 파일을 모은다. 앞뒤 이슈나 다른 일의 커밋은 넣지 않는다.
3. `issue-{N}.md`의 시그니처 표와 맞춰 본다. 표에 있는데 목록에 없거나, 목록에 있는데 이 이슈와 상관없는 파일이 있으면 까닭을 적는다.

**뺄 것**: 테스트 파일(`Assets/01_Script/Tests/` 아래), `.meta`, 씬·프리팹·에셋, 문서(`docs/`), 설정(`.claude/`, `Tools/` 등). 남은 `Assets/01_Script/**/*.cs`가 점검 대상이다.

대상 파일 목록을 보여 준다(파일 / 계층 / 새로 만듦·고침).

## 4. 다섯 가지로 점검

대상 파일을 모두 읽고, 각 항목을 **파일:줄**과 함께 적는다. 고칠 것이 없는 갈래는 "없음"으로 적는다.

| 갈래 | 볼 것 | 이 프로젝트에서의 예 |
| --- | --- | --- |
| 중복 | 같은 로직이 두 번 이상 되풀이되는가 | 같은 문자열 조립, 같은 검사, 같은 `FindObjects` 반복 |
| 이름 | 이름이 의도를 드러내는가 | `i`·`tmp`·`data` 같은 뜻 없는 지역 이름, 하는 일과 다른 메서드 이름, 용어표(`CLAUDE.md`)와 다른 이름 |
| 단일 책임 | 클래스나 메서드 하나가 너무 많은 일을 하는가 | 생성자 하나가 검사와 변환과 표시용 계산을 모두 함, UI가 게임 규칙을 계산함 |
| 불필요한 복잡도 | 매직 넘버, 깊은 중첩, 쓰지 않는 추상화 | `7`을 `DayCount` 대신 씀, 세 겹 이상의 `if`, 한 군데서만 쓰는 인터페이스·도우미·`private` 메서드, 쓰지 않는 `using`·필드 |
| 규칙 위반 | `CLAUDE.md`와 규칙 파일에 어긋나는가 | 접근 한정자 누락, public 필드, 한국어 주석 누락, 매니저가 `TMPro`·`UnityEngine.UI`를 참조, UI가 `Start`가 아닌 곳에서 구독하거나 `OnDestroy`에서 해제하지 않음, 아래 계층이 위 계층을 앎 |

**고치지 않는 것** (발견해도 목록에 넣지 않고 「고치지 않은 것」으로만 적는다)

- `issue-{N}.md`의 「정하면서 내린 판단」에 적힌 것: 일부러 그렇게 정한 것이다.
- 뒤 이슈에서 채울 자리(예: 이슈 2에서 더할 상태): 지금 미리 만들면 새 기능이다.
- 테스트 파일을 고쳐야 하는 것, 지킬 원칙의 "바꾸지 않는 이름"을 건드려야 하는 것.
- 취향 차이일 뿐 다섯 갈래 어디에도 해당하지 않는 것.
- 더 나누면 1~2단계 깊이를 넘는 것(`CLAUDE.md`: 다른 곳에서 다시 쓰지 않는 코드는 과도하게 나누지 않는다).

## 5. ⏸ 고칠 목록 승인

아래 모양으로 보여 주고 **멈춘다.**

| # | 갈래 | 자리 | 지금 | 고친 뒤 | 테스트로 지켜지는가 |
| --- | --- | --- | --- | --- | --- |
| 1 | 불필요한 복잡도 | `Attendance.cs:30` | `for (... i < 7 ...)` | `i < DayCount` | 예 (`AttendanceTests`) |
| 2 | 규칙 위반 | `UI_AttendancePopup.cs:12` | `void Awake()` | `private void Awake()` | 아니오: 컴파일·Play로 확인 |

- 순서는 위험이 작은 것부터(이름·주석 → 매직 넘버 → 중복 → 책임 나누기) 놓는다.
- 「테스트로 지켜지는가」가 "아니오"인 항목(매니저·UI MonoBehaviour)은 EditMode 테스트가 동작을 잡아 주지 못한다는 것을 함께 적는다.
- 고칠 것이 하나도 없으면 그렇다고 알리고 8단계로 간다.

"이 목록대로 고칠까요? 빼거나 더할 항목이 있으면 알려 주세요."

## 6. 하나 고치고 테스트 모두 돌리기

승인된 목록을 순서대로 하나씩 한다.

1. 그 항목 **하나만** 고친다. 고치기 전 내용을 기억해 둔다(7단계에서 되돌릴 때 쓴다).
2. 고친 코드도 `CLAUDE.md` 규칙을 지킨다. 메서드를 나누거나 옮기면 한국어 주석도 함께 옮긴다.
3. 2단계의 방법으로 컴파일하고 EditMode 테스트를 **모두** 돌린다.
4. 컴파일이 되고 테스트가 2단계와 같은 개수로 모두 통과하면 다음 항목으로 간다.

## 7. 깨지면 바로 되돌리고 다른 방법

컴파일 오류가 나거나 테스트가 하나라도 깨지면:

1. **방금 고친 것만 바로 되돌린다.** Edit로 고치기 전 내용으로 복원한다. `git checkout`이나 `git restore`로 파일 전체를 되돌리지 않는다(앞에서 마친 리팩터링까지 사라진다).
2. 테스트를 다시 돌려 초록으로 돌아왔는지 확인한다.
3. 실패 메시지를 읽고, 같은 목적을 이루는 다른 방법으로 6단계를 다시 한다.
4. 한 항목에 **세 번** 실패하면 그 항목은 건너뛴다(되돌린 상태로 둔다). 8단계에서 무엇을 시도했고 왜 안 됐는지 알린다.

테스트를 고쳐서 통과시키지 않는다. 깨진 테스트는 리팩터링이 동작을 바꿨다는 신호다.

**Stop 훅**: `.claude/hooks/domain-tests.sh`는 `4.Domain`을 고친 채 작업을 끝내면 EditMode 테스트를 돌리고 실패하면 알린다. 훅이 실패를 알리면 마지막으로 고친 항목을 되돌린다.

## 8. 전과 후 알리기

모든 항목을 마치면 커밋 검사를 미리 돌려 본다(고친 `.cs` 파일만).

```
dotnet format whitespace Tools/Lint/Lint.csproj --verify-no-changes --include <파일들>
dotnet format style Tools/Lint/Lint.csproj --verify-no-changes --severity warn --include <파일들>
```

검사에 걸리면 공백·이름·접근 한정자만 고치고 테스트를 다시 돌린다.

첫 줄에 이 형식으로 적는다.

> 테스트 통과 N개 → N개, 고친 항목 N개 / 건너뛴 항목 N개

이어서:

- 항목마다 **전 → 후** 한두 줄 (자리, 무엇이 어떻게 바뀌었는지)
- 건너뛴 항목과 그 까닭(시도한 방법, 깨진 테스트)
- 고치지 않은 것: 4단계에서 뺀 것과 대상 밖 파일에서 본 문제
- EditMode 테스트가 지켜 주지 못하는 파일(매니저·UI)을 고쳤으면, Play로 다시 확인할 `issue-{N}.md`의 「Play로 확인」 항목

`issue-{N}.md`의 체크박스는 바꾸지 않는다. 다음 단계(커밋, Play 재확인, 다음 이슈)는 사람이 시킬 때 시작한다.
