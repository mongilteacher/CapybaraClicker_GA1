---
name: tdd-red
description: test-scenarios로 승인한 docs/features/{기능}/issue-{N}.md의 시그니처와 테스트 시나리오를, NotImplementedException만 던지는 빈 껍데기(stub)와 실패하는 NUnit EditMode 테스트로 바꾼다. 구현은 하지 않는다. 예 - /tdd-red 1, 이슈 2를 실패하는 테스트로 만들기.
argument-hint: "[기능] <이슈 번호>"
---

# tdd-red

승인된 테스트 시나리오를 **실패하는 테스트 코드**로 바꾼다(TDD의 Red). 테스트가 컴파일되도록 시그니처대로 빈 껍데기(stub)를 만들고, 테스트가 **"구현이 없어서"** 실패하는 것까지 확인한다.

입력: `$ARGUMENTS`

```
0. 입력 확인 ─ 1. issue-{N}.md 읽기 ─ 2. stub 만들기 ─ 3. 시나리오 → NUnit 테스트
─ 4. 컴파일·EditMode 테스트 돌리기 ─ 5. 결과 알리기
```

## 지킬 원칙

- **만드는 것은 테스트 파일과 stub뿐이다.** stub에 구현을 넣지 않는다. 테스트를 통과시키려고 stub을 고치지 않는다.
- **씬, 프리팹, 에셋(`.asset`, `.prefab`, `.unity`)은 만들거나 고치지 않는다.** 새 `.asmdef`도 만들지 않는다. `.cs`를 만들면 Unity가 `.meta`를 만드는 것은 괜찮다.
- **시그니처와 시나리오를 바꾸지 않는다.** 그대로는 테스트로 옮길 수 없으면 멈추고, 무엇이 왜 안 되는지와 고칠 안을 알린 뒤 답을 기다린다(시그니처나 시나리오를 고칠지는 사람이 정한다).
- `CLAUDE.md`의 코드 규칙을 지킨다: 공백 4칸, 중괄호는 새 줄, 접근 한정자 명시(`private void Awake()`), `[SerializeField] private _camelCase`, 클래스 위 한 줄 한국어 주석.
- 커밋·푸시는 사람이 요청할 때만 한다.

## 0. 입력 확인

- `$ARGUMENTS`가 숫자 하나면 이슈 번호다. 기능은 `docs/features/` 아래 폴더로 정한다. 폴더가 하나면 그 기능, 여럿이면 `issue-{N}.md`가 있는 폴더를 보여 주고 묻는다. `{기능} {번호}`로 오면 그대로 쓴다.
- `docs/features/{기능}/issue-{N}.md`가 없으면 `/test-scenarios {N}`을 먼저 하라고 알리고 멈춘다.
- **상태 줄이 "시나리오 승인"이 아니면 멈춘다.** 시나리오가 아직 승인되지 않았다고 알리고, 승인할지 묻는다. 사람이 승인하면 상태 줄을 "시나리오 승인"으로 바꾸고 진행한다.
- 테스트 파일이 이미 있고 이 이슈의 테스트가 들어 있으면 덮어쓰지 않는다. 무엇이 있는지 알리고 이어서 할지 묻는다.

## 1. issue-{N}.md 읽기

- `## 시그니처`: 파일 자리, 종류, 선언, `### 실패하는 경우` 표
- `## 테스트 시나리오`: 정상 / 경계 / 예외 시나리오
- 머리의 `테스트 파일:` 자리
- 함께 볼 것: 같은 도메인의 기존 코드(앞 이슈에서 이미 만든 파일), 비슷한 기존 테스트(`Assets/01_Script/Tests/Editor/*/`)

## 2. stub 만들기

시그니처 표의 파일을 **"새로 만듦"이면 만들고, "고침"이면 선언만 더한다.** 이미 구현된 기존 멤버는 건드리지 않는다.

- 메서드, 생성자, 프로퍼티 getter의 본문에는 `throw new NotImplementedException();`만 둔다.

  ```csharp
  // 보상표를 검사하고 일차별 보상(Currency)으로 바꿔 들고 있는다
  public Attendance(IReadOnlyList<AttendanceRewardSpec> rewardSpecs)
  {
      throw new NotImplementedException();
  }

  // 보상 금액
  public double Amount => throw new NotImplementedException();
  ```

- 그대로 두는 것(구현이 아니라 선언이다): `const` 값, `[SerializeField] private` 필드, 클래스 특성(`[Serializable]`, `[CreateAssetMenu]`), 상속과 인터페이스, `using`.
- 인터페이스는 선언 그대로 둔다. enum은 시그니처에 적힌 값 그대로 둔다.
- `out` 매개변수가 있어도 본문은 `throw new NotImplementedException();` 한 줄이다(던지면 `out`을 채우지 않아도 컴파일된다).
- MonoBehaviour의 Unity 메서드(`Awake`, `Start`, `OnEnable` 등)도 같다. `protected override void Awake()`는 `base.Awake()`도 부르지 않고 던지기만 한다. 아직 씬에 붙이지 않으므로 Play에는 영향이 없다.
- 주석: 클래스 위 한 줄, 멤버 위에 시그니처의 한 줄 설명. 메서드 안의 단계 주석은 구현할 때 단다.
- 파일 맨 위에 필요한 `using System;`(NotImplementedException)을 넣는다.

## 3. 시나리오 → NUnit 테스트

**자리와 모양**

- 파일: `issue-{N}.md`의 `테스트 파일:` 자리. 클래스 이름은 파일 이름과 같다(예: `AttendanceTests`).
- 클래스 위 한 줄 주석: "{대상}이 정해 둔 규칙을 지키는지 확인하는 테스트."
- 테스트 하나 = 시나리오 하나. 시나리오 순서(정상 → 경계 → 예외)대로 놓는다.
- 각 테스트 위에 `[Test]`, 그리고 본문에 **`// 준비:` / `// 실행:` / `// 확인:`** 주석을 단다. 실행과 확인이 한 줄이면 `// 실행·확인:`으로 쓴다(기존 테스트와 같다).

```csharp
[Test]
public void 확정_보상표로_1일차를_물으면_10_젬을_돌려준다()
{
    // 준비: 확정 보상표로 출석을 만든다.
    Attendance attendance = new Attendance(CreateSpecs());

    // 실행: 1일차의 보상을 읽는다.
    Currency reward = attendance.GetReward(1);

    // 확인: 10 젬이어야 한다.
    Assert.That(reward, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
}
```

**이름**

- 시나리오의 「조건이면 기대 동작이다」를 그대로 밑줄로 잇는다. 대상(`Attendance.GetReward`)과 갈래(`[정상]`)는 이름에 넣지 않는다.
- C# 식별자에 쓸 수 없는 글자는 뺀다: 백틱, 괄호, 쉼표, 가운뎃점, 줄표, 마침표. `1,000,000`은 `1000000`, `-10`은 `음수_10`, `CurrencyType.Ruby`는 `Ruby`로 쓴다.
- 숫자로 시작하면 안 된다. 조건이 숫자로 시작하면 앞에 주어를 붙인다(`6줄이면` → `보상표가_6줄이면`).
- 같은 이름이 둘 생기면 조건을 더 구체적으로 적어 구별한다.

**확인 방법**

| 시나리오의 기대 동작 | 쓰는 것 |
| --- | --- |
| 값을 돌려준다 | `Assert.That(실제, Is.EqualTo(기대))`. `Currency`는 값으로 비교된다 |
| 실수 계산 결과 | `Is.EqualTo(기대).Within(1e-9)` |
| 예외 X가 난다 | `Assert.Throws<X>(() => ...)`. **정확한 타입**을 쓴다. `Assert.Catch<Exception>`처럼 넓게 잡으면 `NotImplementedException`에도 통과해 버린다 |
| 예외 없이 만들어진다 | `Assert.DoesNotThrow(() => ...)` |
| `Try~`가 실패하고 상태가 그대로다 | 반환값 `Is.False`와 상태 값을 각각 확인한다 |

**준비 데이터**

- 기획 값 Spec은 `UpgradeTests.CreateSpec()`처럼 `JsonUtility.FromJson<T>(json)`으로 직렬화 필드(`_camelCase`)를 채워 만든다. 테스트 클래스 아래쪽에 `private static` 도우미 메서드로 둔다.
- JSON으로 쓸 수 없는 값(NaN, 무한대)은 Spec을 만든 뒤 리플렉션으로 그 직렬화 필드에 넣는 도우미를 쓴다(`typeof(T).GetField("_amount", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(spec, double.NaN)`).
- ScriptableObject 에셋을 만들거나 불러오지 않는다. 확정 기획 값은 도우미 안에 그대로 적는다.
- 날짜가 필요하면 `new DateTime(2026, 1, 1)`처럼 고정된 날짜를 쓴다. `DateTime.Now`를 쓰지 않는다.

## 4. 컴파일·EditMode 테스트 돌리기

Unity Editor가 이 프로젝트를 열고 있어야 한다. 명령은 Git Bash에서 돌린다(PATH에 없으면 `export PATH="$PATH:$HOME/AppData/Local/Unity/bin"`).

1. **컴파일**: `unity recompile --json`. 스크립트를 막 만든 직후에는 Unity가 스스로 컴파일하느라 응답이 늦을 수 있으니, 결과가 올 때까지 몇 번 다시 시도한다. `"compilationFailed": true`이면 오류 줄(`"raw"`)을 읽고 테스트나 stub의 **선언**을 고친 뒤 다시 컴파일한다.
2. **테스트 실행**: `unity command test run --mode editor --async-tests`로 시작하고, `unity command test status --detail summary`로 끝났는지 본다. 실행 중이면 몇 초 뒤 다시 묻는다. 모두 통과하면 결과가 오고, 하나라도 실패하면 `"N of M tests failed: 이름, 이름, … and K more"` 오류가 온다. 여기서 실패 수와 전체 수를 얻는다.
3. **실패 내용 보기**: 테스트가 실패하면 `test status`(`--detail failures`를 줘도)와 동기 실행 `test run --result-only` 모두 **실패한 테스트의 이름만** 알려 준다. 실패 메시지는 Unity가 실행할 때마다 새로 쓰는 결과 파일에서 읽는다.
   - 자리: `$HOME/AppData/LocalLow/{회사 이름}/{제품 이름}/TestResults.xml` (Player Settings의 Company Name·Product Name. 이 프로젝트는 `DefaultCompany/CapybaraClicker_GA1`)
   - 파일의 수정 시각이 방금 돌린 시각인지 먼저 본다. 예전 파일이면 실행이 아직 끝나지 않은 것이다.
   - NUnit XML이다. 루트의 `total`·`passed`·`failed`로 개수를 보고, `result`가 `Passed`가 아닌 `test-case`마다 `name`과 `failure/message`를 읽는다.

   ```bash
   python - "$HOME/AppData/LocalLow/DefaultCompany/CapybaraClicker_GA1/TestResults.xml" <<'EOF'
   import sys, xml.etree.ElementTree as ET
   root = ET.parse(sys.argv[1]).getroot()
   print("total", root.get("total"), "passed", root.get("passed"), "failed", root.get("failed"))
   for case in root.iter("test-case"):
       if case.get("result") != "Passed":
           message = case.find("failure/message")
           print("-", case.get("name"), "::", (message.text or "").strip().replace("\n", " | ")[:200])
   EOF
   ```

   - 기존 테스트 수는 `total`에서 새 테스트 수를 뺀 것이고, 기존 테스트가 모두 통과했는지는 실패 목록에 새 테스트만 있는지로 본다.

**판정**

| 결과 | 할 일 |
| --- | --- |
| 새 테스트가 `NotImplementedException`으로 실패 | 맞다. 이것이 Red다 |
| `Assert.Throws<X>`가 "Expected X but was NotImplementedException"으로 실패 | 맞다. 구현이 없어서 실패한 것이다 |
| 컴파일 오류 | 테스트나 stub 선언을 고친다(구현은 넣지 않는다) |
| 다른 이유로 실패(NullReference, 잘못된 준비 데이터, JsonUtility가 필드를 못 채움 등) | 테스트의 준비 코드를 고친다 |
| 새 테스트가 처음부터 통과 | 고치지 않고, 왜 통과하는지 알린다(예: `const` 값만 확인함, 시나리오가 이미 있는 코드를 확인함). 의미 있는 테스트인지 사람에게 묻는다 |
| **기존 테스트가 실패** | 새 stub이 기존 코드와 부딪힌 것이다(같은 이름, 바뀐 선언). 기존 테스트가 모두 통과할 때까지 stub과 테스트를 고친다. 기존 코드는 고치지 않는다 |

**Stop 훅**: `.claude/hooks/domain-tests.sh`는 `4.Domain`을 고친 채 작업을 끝내면 EditMode 테스트를 돌리고, 실패하면 종료 코드 2로 알린다. Red 단계에서는 **새 테스트가 실패하는 것이 정상**이다. 훅이 알린 실패가 새 테스트뿐이면 그대로 두고, 그 안내대로 테스트를 고치지 말고 결과만 알린다.

## 5. 결과 알리기

첫 줄에 이 형식으로 적는다.

> 새 테스트 N개 중 N개 실패, 기존 테스트 N개 통과

이어서:

- 만든 파일: stub 파일 목록과 테스트 파일
- 실패 이유 요약: `NotImplementedException`으로 실패한 개수, 예외 타입이 달라 실패한 개수
- 처음부터 통과한 테스트가 있으면 이름과 까닭
- 시나리오에서 테스트로 옮기며 정한 것(이름을 바꾼 것, 리플렉션 도우미를 쓴 것 등)

다음 단계(stub을 구현해 테스트를 통과시키기)는 사람이 시킬 때 시작한다.
