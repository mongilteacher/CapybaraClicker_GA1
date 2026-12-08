---
name: tdd-green
description: tdd-red로 만든 실패하는 EditMode 테스트를 하나씩, 통과시키는 최소한의 구현만 써서 모두 통과시키고 docs/features/{기능}/issue-{N}.md의 시나리오를 [x]로 바꾼다. 테스트 파일은 고치지 않는다. 예 - /tdd-green 1, 이슈 2 테스트 통과시키기.
argument-hint: "[기능] <이슈 번호>"
---

# tdd-green

지금 실패하는 테스트를 **통과시키는 최소한의 구현**만 쓴다(TDD의 Green). 실패하는 테스트를 하나씩 골라 통과시키고, 통과할 때마다 시나리오에 체크한다.

입력: `$ARGUMENTS`

```
0. 입력 확인 ─ 1. 테스트 돌려 실패 목록 확인 ─┬─ 2. 첫 실패 테스트를 통과시킬 최소 코드
                                              ├─ 3. 모두 다시 돌리기 (그 테스트 실패면 최대 5번 고침 / 깨진 테스트 있으면 되돌림)
                                              ├─ 4. issue-{N}.md 시나리오 [x]
                                              └─ 5. 다음 실패 테스트로 ─▶ 6. 결과 알리기
```

## 지킬 원칙

- **테스트 파일은 고치지 않는다.** 테스트가 틀려 보여도(기대값, 준비 데이터, 이름) 고치지 말고 멈춰서 알린다.
- **테스트에 없는 기능은 만들지 않는다.** 지금 실패하는 테스트가 요구하는 것만 쓴다. 다음 이슈에서 쓸 상태·메서드·검사를 미리 넣지 않는다.
- **쓰지 않는 추상화를 만들지 않는다.** 새 인터페이스, 기반 클래스, 도우미 클래스, 확장 메서드를 만들지 않는다. 같은 클래스 안의 `private` 메서드로 나누는 것도 두 군데 이상에서 쓸 때만 한다(`CLAUDE.md`: 1~2단계 깊이까지만).
- **「Play로 확인」 완료 조건은 이 단계에서 만들지 않는다.** 테스트가 부르지 않는 매니저·UI(MonoBehaviour) stub은 `NotImplementedException` 그대로 둔다. 씬, 프리팹, 에셋도 만들거나 고치지 않는다.
- **시그니처를 바꾸지 않는다.** `issue-{N}.md`의 시그니처(이름, 매개변수, 반환 타입, 예외 타입)대로 구현한다. 시그니처를 바꿔야만 통과할 수 있으면 멈추고 알린다.
- **`CLAUDE.md`의 코드 규칙을 지킨다.** 공백 4칸, 중괄호는 새 줄, 접근 한정자 명시, private 필드 `_camelCase`, 메서드 안 단계마다 한국어 주석 한 줄. 최소한의 구현이라도 주석은 단다.
- 커밋·푸시는 사람이 요청할 때만 한다.

## 0. 입력 확인

- `$ARGUMENTS`가 숫자 하나면 이슈 번호다. 기능은 `docs/features/` 아래 폴더로 정한다. 폴더가 하나면 그 기능, 여럿이면 `issue-{N}.md`가 있는 폴더를 보여 주고 묻는다. `{기능} {번호}`로 오면 그대로 쓴다.
- `docs/features/{기능}/issue-{N}.md`가 없거나, 머리의 `테스트 파일:`이 아직 없으면 `/test-scenarios {N}` → `/tdd-red {N}`을 먼저 하라고 알리고 멈춘다.
- 읽을 것: `issue-{N}.md`(시그니처, 실패하는 경우 표, 시나리오), 테스트 파일, stub 파일들, 비슷한 기존 구현(`Assets/01_Script/Outgame/Upgrade/4.Domain/Upgrade.cs`, `Currency.cs`)

## 1. 테스트 돌려 실패 목록 확인

Unity Editor가 이 프로젝트를 열고 있어야 한다. 명령은 Git Bash에서 돌린다(PATH에 없으면 `export PATH="$PATH:$HOME/AppData/Local/Unity/bin"`).

**돌리는 방법** (2·3단계에서도 똑같이 쓴다)

1. 컴파일: `unity recompile --json`. 파일을 고친 직후에는 응답이 늦을 수 있으니 결과가 올 때까지 몇 번 다시 시도한다. `"compilationFailed": true`이면 오류 줄(`"raw"`)을 읽는다.
2. 실행: `unity command test run --mode editor --async-tests`, 그다음 `unity command test status --detail summary`를 끝날 때까지 몇 초 간격으로 묻는다. 모두 통과하면 결과가 오고, 실패가 있으면 `"N of M tests failed: …"` 오류가 온다.
3. 실패 메시지: `test status`는 실패한 테스트의 이름만 알려 주므로, `$HOME/AppData/LocalLow/DefaultCompany/CapybaraClicker_GA1/TestResults.xml`(수정 시각이 방금인지 먼저 확인)에서 읽는다.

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

**확인할 것**

- 실패 목록에서 **이 이슈의 테스트 파일**에 든 테스트만 고를 대상으로 삼는다. 처음부터 다른 테스트가 실패하고 있으면, 이 이슈와 상관없는 실패이므로 손대지 않고 알린 뒤 진행할지 묻는다.
- 실패 개수를 적어 둔다(6단계의 「실패 N개」).
- 이미 모두 통과하면 4단계(체크)만 맞추고 6단계로 간다.

**순서**: 「첫 번째 실패 테스트」는 결과 목록 순서(가나다순)가 아니라 **테스트 파일에 적힌 순서**(정상 → 경계 → 예외)다. 앞 테스트가 만든 구현 위에 뒤 테스트를 쌓기 위해서다.

## 2. 첫 실패 테스트를 통과시킬 최소 코드

- 그 테스트 하나를 통과시키는 데 **꼭 필요한 줄만** 쓴다. 테스트가 확인하지 않는 검사·분기·필드는 넣지 않는다.
- 다만 이미 통과한 테스트를 깨뜨리지 않아야 하고, 시그니처의 예외 타입은 지킨다(`ArgumentException`을 기대하는 테스트에 `ArgumentNullException`을 던지면 `Assert.Throws`의 정확한 타입 검사에서 실패한다).
- 예외 메시지는 시그니처의 「실패하는 경우」에 적힌 내용(일차, 금액, 개수 등)을 담는다.
- 일부러 틀린 값을 하드코딩하지 않는다(예: 테스트가 10을 기대한다고 `return 10;`). 기획 값은 입력(Spec)에서 읽는다. 최소한이란 "기능을 덜 만든다"이지 "가짜로 맞춘다"가 아니다.
- 어떤 테스트가 부르는 stub 멤버(예: `AttendanceRewardSpec.Amount`)도 그 테스트를 위해 필요하면 함께 구현한다. 테스트가 부르지 않는 stub은 그대로 둔다.
- 기존 코드(다른 도메인)는 고치지 않는다. 고쳐야만 통과하면 멈추고 알린다.

## 3. 모두 다시 돌리기

1단계의 방법으로 EditMode 테스트를 **모두** 돌리고 판정한다.

| 결과 | 할 일 |
| --- | --- |
| 그 테스트가 통과하고, 전에 통과하던 테스트도 모두 통과 | 4단계로 |
| 그 테스트가 아직 실패 (컴파일 오류 포함) | 오류를 읽고 구현을 고친 뒤 다시 돌린다. **그 테스트 하나에 최대 5번**. 5번째에도 실패하면 원인(실패 메시지, 시도한 것, 왜 안 되는지)을 알리고 멈춘다 |
| 전에 통과하던 테스트가 깨짐 | **방금 바꾼 것만** 되돌린다(Edit로 이전 내용으로 복원. `git checkout`으로 파일 전체를 되돌리면 앞에서 통과시킨 구현까지 사라지므로 쓰지 않는다). 그다음 다른 방법으로 2단계를 다시 한다. 이것도 5번 안에 센다 |
| 다른 실패 테스트도 함께 통과 | 괜찮다. 4단계에서 함께 체크한다 |

**Stop 훅**: `.claude/hooks/domain-tests.sh`는 `4.Domain`을 고친 채 작업을 끝내면 EditMode 테스트를 돌리고 실패하면 알린다. 도중에 멈춰서(5번 실패 등) 훅이 실패를 알리면, 테스트를 고치지 말고 어디서 멈췄는지 알린다.

## 4. issue-{N}.md 시나리오 [x]

- 통과한 테스트에 해당하는 시나리오를 `- [ ]`에서 `- [x]`로 바꾼다.
- 테스트와 시나리오는 이름으로 잇는다. 테스트 이름은 시나리오의 「조건이면 기대 동작이다」를 밑줄로 이은 것이다(숫자로 시작하지 않게 주어를 붙이거나, 쓸 수 없는 글자를 뺀 경우가 있다). 어느 시나리오인지 헷갈리면 테스트 본문의 준비·확인 주석과 견준다.
- 이번에 함께 통과한 다른 테스트의 시나리오도 함께 체크한다.
- `## Play로 확인` 체크박스는 건드리지 않는다.

## 5. 다음 실패 테스트로

3단계의 결과에서 남은 실패 테스트 가운데, 테스트 파일 순서로 첫 번째를 골라 2단계부터 되풀이한다.

## 6. 결과 알리기

모두 통과하면 마지막으로 커밋 검사를 미리 돌려 본다(바꾼 `.cs` 파일만).

```
dotnet format whitespace Tools/Lint/Lint.csproj --verify-no-changes --include <파일들>
dotnet format style Tools/Lint/Lint.csproj --verify-no-changes --severity warn --include <파일들>
```

검사에 걸리면 공백·이름·접근 한정자만 고치고 테스트를 다시 돌려 모두 통과하는지 본다.

첫 줄에 이 형식으로 적는다.

> 실패 N개 → 0개

이어서:

- 바꾼 파일과 각 파일에서 구현한 멤버
- 아직 stub(`NotImplementedException`)으로 남은 멤버와 그 까닭(「Play로 확인」에서 구현할 매니저·UI 등)
- 고치다 되돌린 것, 여러 번 시도한 테스트가 있으면 무엇 때문이었는지
- 이슈 `issue-{N}.md`에서 [x]로 바꾼 시나리오 수

다음 단계(리팩터링이나 「Play로 확인」 구현)는 사람이 시킬 때 시작한다.
