---
name: tdd-auto-loop
description: 이슈 번호(또는 2-5 같은 범위)를 받아 시나리오 → Red → Green → 완료 조건 검증 → Refactor → 커밋을 사람에게 묻지 않고 끝까지 돌린다. 단계마다 서브에이전트를 따로 띄우고 결과는 정해진 JSON으로만 받는다. 모호하거나 조건을 못 채우면 issue-{N}.md에 STOP을 적고 멈춘다. 화면 연결과 Play 확인은 하지 않고 사람이 볼 목록으로 남긴다. 예 - /tdd-auto-loop 2, /tdd-auto-loop 2-5.
argument-hint: "[기능] <이슈 번호 | 시작-끝>"
---

# tdd-auto-loop

이슈를 받아 TDD 이슈 사이클을 **사람에게 묻지 않고** 끝까지 돌린다. 이 세션은 지휘만 한다. 단계마다 서브에이전트를 띄우고, 돌아온 JSON을 보고 다음 단계로 갈지, 다시 할지, 멈출지(STOP)를 정한다.

입력: `$ARGUMENTS`

## 순서

TDD 이슈 사이클 가운데 이 Skill이 하는 것과 하지 않는 것:

| # | 단계 | 이 Skill | 누가 | 따르는 것 |
| --- | --- | --- | --- | --- |
| 0 | 사전 점검 | 함 | 이 세션 | 이 문서 |
| 1 | 시나리오 | 함 | 서브에이전트 (`general-purpose`) | `.claude/skills/test-scenarios/SKILL.md` |
| 2 | Red | 함 | 서브에이전트 (`general-purpose`) | `.claude/skills/tdd-red/SKILL.md` |
| 3 | Green | 함 | 서브에이전트 (`general-purpose`) | `.claude/skills/tdd-green/SKILL.md` |
| 4 | 화면 연결 (씬·프리팹·매니저·UI 구현) | **하지 않음** | 사람 | 끝날 때 목록으로 남김 |
| 5 | Play 확인 | **하지 않음** | 사람 | 끝날 때 목록으로 남김 |
| 6 | 완료 조건 검증 | 함 | `ac-verifier` 에이전트 | `.claude/agents/ac-verifier.md` |
| 7 | Refactor | 함 | 서브에이전트 (`general-purpose`) | `.claude/skills/tdd-refactor/SKILL.md` |
| 8 | 커밋 | 함 | 이 세션 | 이 문서 |

진행은 단계마다 한 줄로 쓴다. 이 밖의 중간 설명은 쓰지 않는다.

```
[이슈 2] 시작
[사전 점검] OK
[시나리오] OK (EditMode 완료 조건 3, 시나리오 14, 이미 동작 2)
[Red] OK (새 테스트 14: 구현 없음 10, 아직 안 함 2, 이미 동작 2)
[Green] 다시 (1번째 실패: 남은 실패 2)
[Green] OK (2번째, 실패 12 → 0)
[검증] OK (EditMode 3/3)
[Refactor] OK (고침 2, 미룸 1)
[커밋] OK (a1b2c3d)
```

멈추면 `[Green] STOP(3번 실패)`, `[Red] STOP(그 밖의 실패 1)`처럼 쓴다.

## 지킬 원칙

- **사람에게 묻지 않는다.** 하위 Skill의 멈춤(⏸ 승인)은 스스로 통과한다. 모호하면 추측하지 않고 STOP한다.
- **이 세션은 코드 본문을 보지 않는다.** `.cs` 파일을 Read하거나 `git diff`로 내용을 보지 않는다. 코드는 서브에이전트만 본다. 이 세션이 읽는 것은 문서(`issues.md`, `issue-{N}.md`), `git status`·`git log`·`git diff --name-only` 같은 파일 이름 목록, 그리고 서브에이전트의 JSON뿐이다.
- **단계마다 새 서브에이전트를 띄운다.** Agent(Task) 도구로, `run_in_background: false`로 하나씩 차례로 띄운다. 단계끼리 서브에이전트를 이어 쓰지 않는다.
- **검증과 Green을 나눈다.** 완료 조건 검증은 반드시 `ac-verifier` 에이전트로 하고, Green을 한 서브에이전트에게 맡기지 않는다.
- **씬·프리팹·에셋은 아무 단계도 고치지 않는다.** 화면 연결은 사람의 일이다.
- **푸시하지 않는다.** 커밋까지만 한다.

## 자율 모드 블록

모든 서브에이전트 요청 **끝에 그대로** 붙인다.

```
## 자율 모드
- 하위 Skill의 사람 승인(⏸ 멈춤)은 스스로 통과한다. 승인받은 것으로 보고 다음 단계로 간다. 문서의 상태 줄도 승인된 값으로 바꾼다.
- 묻지 마라. 모호하면 STOP, 추측 금지. STOP이면 status를 "STOP"으로, reason에 무엇이 왜 모호한지 한 문장으로 적는다.
- 출력은 정해진 JSON 한 블록만(```json ... ```), 그 밖의 글은 쓰지 않는다.
```

## 0. 사전 점검 (이 세션)

**입력 해석**

- `$ARGUMENTS`가 `2`면 이슈 2, `2-5`면 이슈 2, 3, 4, 5를 차례로 돌린다. 앞에 기능 이름이 오면(`attendance 2-5`) 그 기능이다.
- 기능 이름이 없으면 `docs/features/` 아래 `issues.md`가 있는 폴더를 쓴다. 여럿이면 STOP(어느 기능인지 모호함).
- 범위에서 한 이슈가 STOP이면 그 뒤 이슈는 돌리지 않는다.

**이슈마다 점검** (하나라도 어기면 `[사전 점검] STOP(이유)`)

1. `docs/features/{기능}/issues.md`에 `## 이슈 {N}.` 절이 있고, 그 안에 완료 조건(Given-When-Then)이 하나 이상 있다.
2. `git status --porcelain`이 비어 있다. 앞 이슈의 결과까지 커밋된 상태에서 시작해야 커밋에 이번 이슈의 파일만 담긴다.
3. `docs/features/{기능}/issue-{N}.md`가 아직 없다. 있으면 이미 손댄 이슈라 어디서 이어야 할지 모호하므로 STOP이다.
4. Unity Editor가 이 프로젝트를 열고 있다: `unity recompile --json`이 답한다(PATH에 없으면 `export PATH="$PATH:$HOME/AppData/Local/Unity/bin"`). 몇 번 다시 시도해도 답이 없으면 STOP이다.

사전 점검의 STOP은 파일에 적지 않는다(작업 트리를 더럽히지 않기 위해서다). 이 세션의 출력으로만 알린다.

**EditMode 완료 조건 세기**: 이슈 절의 완료 조건 가운데 「Play로 확인」이 아닌 것의 수를 센다. 0이면 Red와 Green을 건너뛴다(아래 2·3단계 참고).

## 서브에이전트 다루기 (공통)

- 요청은 아래 단계별 **요청 틀**에 `{기능}`, `{N}` 등을 채우고 끝에 자율 모드 블록을 붙여 보낸다.
- 돌아온 글에서 ```` ```json ```` 블록 하나를 꺼내 읽는다. 블록이 없거나, 여럿이거나, JSON으로 읽히지 않거나, 그 단계에 정해 둔 키가 빠졌거나 타입이 다르면 **모양이 틀린 것**이다.
- **모양이 틀리면**: 같은 요청에 "앞 응답이 정해진 JSON 모양이 아니었다. 정해진 모양의 JSON 한 블록만 내라."를 더해 새 서브에이전트로 **1번** 다시 한다. 또 틀리면 `STOP(JSON 모양 틀림)`이다. 다시 하기 전에 앞 서브에이전트가 남긴 변경을 되돌리지 않는다(이어서 하게 한다).
- JSON의 `status`가 `"STOP"`이면 그 단계의 STOP이다. `reason`을 그대로 STOP 이유로 쓴다.
- **JSON 모양은 바꾸지 않는다.** 아래 예시의 키를 모두 쓰고, 값만 그때그때 다르다. 값이 없으면 `null`이나 `[]`를 쓴다.

## 1. 시나리오

**요청 틀**

```
.claude/skills/test-scenarios/SKILL.md 를 읽고 그 순서대로 기능 {기능}의 이슈 {N}을 진행하라.
- 시그니처 승인(②)과 시나리오 승인(⑦)은 스스로 통과하고, issue-{N}.md 상태 줄을 "시나리오 승인"으로 바꾼다.
- 이미 있는 코드가 이미 만족하는 시나리오(구현을 더하지 않아도 테스트가 통과할 것)는 그 줄 끝에 「(이미 동작)」을 붙이고 already_working에 적는다. 확신할 수 없으면 붙이지 않는다.
- 문서(prd.md의 ADR·용어 정의, spec-fixed.md의 파일 구성)에 없는 public 클래스·파일을 새로 정해야 하면 STOP이다. private 멤버, 지역 이름은 스스로 정해도 된다.
- 완료 조건이 서로 어긋나거나 문서끼리 어긋나 하나를 골라야 하면 STOP이다.
- 「Play로 확인」 완료 조건은 issue-{N}.md의 「## Play로 확인」에 체크박스로 옮기고 play_criteria에 적는다.
- 코드(.cs)는 만들지 않는다.
끝나면 아래 모양의 JSON 한 블록만 낸다.
```

**JSON**

```json
{
  "stage": "scenarios",
  "status": "OK",
  "reason": null,
  "issue_file": "docs/features/attendance/issue-2.md",
  "test_file": "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs",
  "editmode_criteria": 3,
  "scenarios": { "normal": 4, "boundary": 6, "exception": 4 },
  "already_working": ["[정상] Attendance.GetReward — 확정 보상표로 1일차를 물으면 10 젬을 돌려준다"],
  "unmapped_criteria": [],
  "play_criteria": ["Given 출석 창이 열린 상태, When 보상 수령을 누르면, Then 젬이 늘어난다."],
  "new_names": ["Attendance.ClaimedCount"],
  "files": ["docs/features/attendance/issue-2.md"]
}
```

**STOP 조건**

- `status`가 `"STOP"`이다.
- `editmode_criteria`가 1 이상인데 시나리오 합계(`normal + boundary + exception`)가 **5개보다 적다**.
- `unmapped_criteria`가 비어 있지 않다(시나리오로 잇지 못한 EditMode 완료 조건이 있다).
- `files`에 `docs/` 밖의 파일이 있다(시나리오 단계는 코드를 만들지 않는다).

`editmode_criteria`가 0이면 시나리오 수는 보지 않는다. 시그니처와 「Play로 확인」만 적힌 issue-{N}.md로 넘어간다.

## 2. Red

`editmode_criteria`가 0이면 `[Red] 건너뜀 (EditMode 완료 조건 없음)`으로 쓰고 3단계도 건너뛴다. 그 이슈의 완료 조건은 모두 「Play로 확인」 목록에 남는다.

**요청 틀**

```
.claude/skills/tdd-red/SKILL.md 를 읽고 그 순서대로 기능 {기능}의 이슈 {N}을 진행하라.
- 테스트를 돌린 뒤 TestResults.xml의 실패 메시지를 읽어, 새 테스트의 실패를 셋으로 나눠 센다.
  - not_implemented: NotImplementedException 때문에 실패 (구현이 없어서)
  - not_yet_doing: 있는 코드가 실행됐지만 아직 그 일을 하지 않아서 기대값과 다름 (예: "Expected: 1 But was: 0", "Expected: <ArgumentException> But was: null")
  - other: 그 밖. 컴파일 오류, 테스트 준비 코드에서 난 예외(NullReferenceException, JsonUtility가 필드를 못 채움 등), 시나리오·확정 스펙과 맞지 않는 잘못된 Assert. 어느 쪽인지 확신할 수 없으면 other로 센다.
- 처음부터 통과한 새 테스트는 passed_from_start에 적고, 그 가운데 issue-{N}.md에서 「(이미 동작)」으로 표시되지 않은 것은 passed_from_start_unmarked에도 적는다.
- other가 있어도 고치려고 stub에 구현을 넣지 않는다. 테스트 준비 코드를 고쳐 other를 없앨 수 있으면 고치고 다시 돌린 결과를 낸다.
끝나면 아래 모양의 JSON 한 블록만 낸다.
```

**JSON**

```json
{
  "stage": "red",
  "status": "OK",
  "reason": null,
  "new_tests": 14,
  "failed": 12,
  "fail_reasons": { "not_implemented": 10, "not_yet_doing": 2, "other": 0 },
  "other_details": [],
  "passed_from_start": ["확정_보상표로_1일차를_물으면_10_젬을_돌려준다"],
  "passed_from_start_unmarked": [],
  "existing_passed": 48,
  "existing_failed": 0,
  "files": [
    "Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs",
    "Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs"
  ]
}
```

`other_details`는 `["테스트이름 :: 실패 메시지 앞 150자"]` 꼴이다.

**STOP 조건**

- `status`가 `"STOP"`이다.
- `fail_reasons.other`가 1 이상이다(`STOP(그 밖의 실패 N)`).
- `passed_from_start_unmarked`가 비어 있지 않다(`STOP(표시 없이 통과 N)`).
- `existing_failed`가 1 이상이다(새 stub이 기존 코드를 깨뜨렸다).
- `failed + passed_from_start`가 `new_tests`와 다르다(센 값이 맞지 않는다).
- `files`에 씬·프리팹·에셋(`.unity`, `.prefab`, `.asset`)이 있다.

## 3. Green

**요청 틀**

```
.claude/skills/tdd-green/SKILL.md 를 읽고 그 순서대로 기능 {기능}의 이슈 {N}을 진행하라.
- 이번이 {k}번째 Green이다. 앞 시도가 남긴 구현이 있으면 그 위에서 이어 간다.
- 테스트 파일을 고쳐야만 통과할 수 있으면 고치지 말고 needs_test_change를 true로 하고 STOP한다.
- issue-{N}.md의 시그니처를 바꿔야만 통과할 수 있으면 needs_signature_change를 true로 하고 STOP한다.
- 화면 연결(씬·프리팹·매니저·UI의 「Play로 확인」 구현)은 하지 않는다. 테스트가 부르지 않는 stub은 그대로 두고 stubs_left에 적는다.
끝나면 아래 모양의 JSON 한 블록만 낸다.
```

**JSON**

```json
{
  "stage": "green",
  "status": "OK",
  "reason": null,
  "attempt": 1,
  "failing_before": 12,
  "failing_after": 0,
  "total": 62,
  "passed": 62,
  "broken_existing": [],
  "needs_test_change": false,
  "needs_signature_change": false,
  "checked_scenarios": 12,
  "stubs_left": ["AttendanceManager.TryClaim", "UI_AttendancePopup.OnClaimClicked"],
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs", "docs/features/attendance/issue-2.md"]
}
```

**다시 하기 (Green만 최대 3번)**

- `failing_after`가 1 이상이거나 `broken_existing`이 비어 있지 않으면 `[Green] 다시 (k번째 실패: …)`로 쓰고 `k + 1`번째 Green 서브에이전트를 새로 띄운다.
- 3번째에도 그러면 `[Green] STOP(3번 실패)`다.
- JSON 모양이 틀린 것도 Green의 시도 하나로 센다(Green에는 「모양 틀림 1번 다시」를 따로 두지 않는다).

**곧바로 STOP** (다시 하지 않는다)

- `needs_test_change`가 true다(`STOP(테스트를 고쳐야 통과)`).
- `needs_signature_change`가 true다.
- 테스트 파일이 Green 동안 바뀌었다. Red가 끝났을 때 이 세션이 `git hash-object <테스트 파일>`을 적어 두고, Green 뒤 다시 구해 다르면 `STOP(Green이 테스트 파일을 고침)`이다(내용은 보지 않고 해시만 비교한다).
- `files`에 씬·프리팹·에셋이 있다.

## 6. 완료 조건 검증

**요청 틀** (`subagent_type: "ac-verifier"`)

```
기능 {기능}의 이슈 {N}을 검증하라.
- 이번 자율 루프는 화면 연결(씬·프리팹·매니저·UI 구현)을 하지 않았다. 「Play로 확인」 완료 조건은 판정하지 말고 play_criteria에 문장만 옮겨 적는다.
- EditMode 완료 조건마다 verdict를 pass(✅) / partial(⚠️) / fail(❌) 가운데 하나로 정하고, evidence에 근거 파일:줄을 적는다.
- 빠진 곳마다 더할 테스트 시나리오를 suggested_scenarios에 적는다.
- 아래 모양의 JSON 한 블록만 낸다. 에이전트 정의의 표·보고서 모양 대신 이 JSON을 쓴다.
```

**JSON**

```json
{
  "stage": "verify",
  "status": "OK",
  "reason": null,
  "criteria": [
    {
      "text": "Given 기록이 없는 계정, When 출석을 받으면, Then 1일차 보상을 받고 받은 칸 수가 1이 된다.",
      "verdict": "pass",
      "evidence": "AttendanceTests.cs:260, Attendance.cs:72"
    }
  ],
  "play_criteria": ["Given 출석 창이 열린 상태, When 보상 수령을 누르면, Then 젬이 늘어난다."],
  "suggested_scenarios": ["[경계] Attendance.TryClaim — 받은 칸 수가 7이면 …"]
}
```

`editmode_criteria`가 0이면 `criteria`는 `[]`다.

**STOP 조건**

- `status`가 `"STOP"`이다.
- `criteria`의 개수가 사전 점검에서 센 EditMode 완료 조건 수와 다르다.
- `criteria`에 `verdict`가 `"pass"`가 아닌 것이 하나라도 있다(`STOP(완료 조건 미충족 N)`). 추측하지 않으므로 `partial`도 STOP이다.

`suggested_scenarios`는 자동으로 더하지 않는다. 끝날 때의 보고에 남긴다.

## 7. Refactor

**요청 틀**

```
.claude/skills/tdd-refactor/SKILL.md 를 읽고 그 순서대로 기능 {기능}의 이슈 {N}을 진행하라.
- 이번 이슈의 파일은 아직 커밋하지 않았으므로 git status / git diff로 찾는다.
- 고칠 목록 승인(⏸)은 스스로 통과하되, 「테스트로 지켜지는가」가 "예"인 항목만 고친다. "아니오"인 항목(매니저·UI MonoBehaviour)은 고치지 않고 deferred_untested에 적는다.
- 한 항목이 세 번 실패하면 skipped에 적고 넘어간다. 끝났을 때 테스트가 시작할 때와 같은 개수로 모두 통과해야 한다.
- 끝나면 커밋 전 점검을 한다:
  - stubs_left: 이번 이슈의 파일에 남은 NotImplementedException 멤버 (클래스.멤버)
  - attached_lifecycle_stubs: 그 가운데 Unity 메시지 메서드(Awake, Start, OnEnable, OnDisable, OnDestroy, Update 등)이면서, 그 클래스의 스크립트 guid(.cs.meta)가 Assets/00_Scene/*.unity 나 Assets/02_Prefab/**/*.prefab 에 나오는 것. 이것이 있으면 Play를 누르는 순간 예외가 난다.
  - lint_ok: 고친 .cs와 이번 이슈의 .cs 파일에 대해 SKILL.md 8단계의 dotnet format 두 검사가 모두 통과했는가
끝나면 아래 모양의 JSON 한 블록만 낸다.
```

**JSON**

```json
{
  "stage": "refactor",
  "status": "OK",
  "reason": null,
  "tests_before": 62,
  "tests_after": 62,
  "failed_after": 0,
  "applied": [
    { "place": "Attendance.cs:30", "category": "중복", "before": "메시지 세 곳의 {i + 1}", "after": "루프의 int day = i + 1" }
  ],
  "skipped": [],
  "deferred_untested": [
    { "place": "UI_AttendancePopup.cs:24", "category": "중복", "before": "_slots null 검사 두 번", "after": "count 먼저 구하기" }
  ],
  "stubs_left": ["AttendanceManager.TryClaim"],
  "attached_lifecycle_stubs": [],
  "lint_ok": true,
  "files": ["Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs"]
}
```

**STOP 조건**

- `status`가 `"STOP"`이다.
- `failed_after`가 1 이상이거나 `tests_after`가 `tests_before`와 다르다(`STOP(리팩터 뒤 테스트 깨짐)`).
- `attached_lifecycle_stubs`가 비어 있지 않다(`STOP(씬·프리팹에 붙은 컴포넌트에 stub이 남음)`). 이대로 커밋하면 Play가 깨진다.
- `lint_ok`가 false다(커밋 훅에 막힌다).
- `files`에 씬·프리팹·에셋이나 테스트 파일이 있다.

## 8. 커밋 (이 세션)

1. **담을 파일**: 1·2·3·7단계 JSON의 `files`를 모두 합친다. 그 가운데 새로 만든 파일은 같은 자리의 `.meta`도 더한다(Unity가 만든다).
2. `git status --porcelain`과 견준다.
   - 목록에 있는 파일만 `git add`한다. `git add -A`나 `git add .`를 쓰지 않는다.
   - `git status`에는 있는데 목록에 없는 파일: `Assets/01_Script/` 아래 `.cs`면 STOP(어느 단계가 바꿨는지 모름). 그 밖(`ProjectSettings/`, Unity가 다시 쓴 파일 등)은 담지 않고 끝날 때 「커밋하지 않은 변경」으로 알린다.
3. 메시지: 첫 줄은 `feat: {기능의 한국어 이름} 이슈 {N} {issues.md의 이슈 제목}`(예: `feat: 출석 이슈 2 오늘 보상 받기`). 담은 파일이 `docs/` 아래뿐이면(EditMode 완료 조건이 없던 이슈) `docs:`로 시작한다. 본문에 단계별 결과를 한 줄씩 적고, 마지막 줄에 아래 저작자 줄을 붙인다.

   ```
   Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
   ```

4. 커밋 훅(Husky)에 막히면 `STOP(커밋 훅: 첫 오류 줄)`이다. `--no-verify`를 쓰지 않는다.
5. 커밋에 성공하면 `[커밋] OK (짧은 해시)`. 푸시하지 않는다.

## STOP일 때

1. `docs/features/{기능}/issue-{N}.md` 맨 끝에 아래 절을 더한다(파일이 없으면 만든다). 이미 이 절이 있으면 그 아래에 항목을 더한다.

   ```markdown
   ## 자율 루프 STOP

   - 날짜: 2026-12-08
   - 단계: Green (3번째)
   - 이유: 3번 실패. 남은 실패 2개 — 같은_날_두_번_받으면_false를_돌려준다 :: Expected: False But was: True
   - 마친 단계: 시나리오 OK, Red OK
   - 커밋하지 않은 변경: Attendance.cs, AttendanceTests.cs, issue-2.md
   - 사람이 볼 것: 같은 날 판정 규칙이 spec-fixed.md와 맞는지
   ```

   이유는 서브에이전트 JSON의 `reason`·`other_details`·`criteria` 등에서 그대로 옮긴다. 이 세션이 코드를 읽어 원인을 추측하지 않는다.
2. 변경을 되돌리지 않고, 커밋하지 않는다. 사람이 그 자리에서 이어 볼 수 있게 둔다.
3. 범위로 돌리는 중이면 뒤 이슈는 시작하지 않는다.
4. 사람에게 묻지 않고 「끝날 때」 보고로 간다.
5. Stop 훅(`.claude/hooks/domain-tests.sh`)이 실패한 테스트를 알려도 고치지 않는다. 이미 STOP으로 적었다고 한 줄로 답하고 끝낸다.

사전 점검의 STOP은 1번을 하지 않는다(위 0단계 참고).

## 끝날 때

돌린 이슈마다 아래를 남긴다(이 세션의 마지막 출력).

**단계별 결과**

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| 사전 점검 | OK | EditMode 완료 조건 3, Play 4 |
| 시나리오 | OK | 정상 4 / 경계 6 / 예외 4, 이미 동작 2 |
| Red | OK | 새 테스트 14: 구현 없음 10, 아직 안 함 2, 이미 동작 2 |
| Green | OK (2번째) | 실패 12 → 0, 전체 62 통과 |
| 검증 | OK | EditMode 3/3 pass |
| Refactor | OK | 고침 1, 미룸 1, 건너뜀 0 |
| 커밋 | OK | `a1b2c3d feat: 출석 이슈 2 오늘 보상 받기` |

건너뛴 단계는 「건너뜀」, 가지 못한 단계는 「—」로 적는다.

**사람이 할 일**

- 「Play로 확인」 완료 조건: 검증 JSON의 `play_criteria`(검증 전에 멈췄으면 시나리오 JSON의 것). EditMode 완료 조건이 없어 Red·Green을 건너뛴 이슈는 그 완료 조건 전부.
- 화면 연결(사이클 4단계)로 채울 stub: Refactor JSON의 `stubs_left`(없으면 Green JSON의 것)
- Refactor가 미룬 항목: `deferred_untested` (Play로 확인한 뒤 손으로 고칠 것)
- ac-verifier가 제안한 시나리오: `suggested_scenarios`
- STOP이면: 단계, 이유, issue-{N}.md의 「자율 루프 STOP」 절 자리
- 커밋하지 않은 변경이 있으면 그 파일 목록

범위로 돌렸으면 맨 위에 한 줄로 `이슈 2 OK, 이슈 3 OK, 이슈 4 STOP(Red), 이슈 5 돌리지 않음`처럼 요약한다.
