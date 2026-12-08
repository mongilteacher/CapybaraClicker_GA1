# 출석체크 PRD

- 근거 문서: `spec-original.md`(기능 정의서), `spec-fixed.md`(확정 스펙)
- 상태: 기술 결정 확정 (구조는 A안, 엔티티 중심)

## 1. 개요

### 목적

플레이어가 하루에 한 번 게임에 들어올 이유를 만든다. 매일 출석하면 골드나 젬을 보상으로 받고, 7일이 한 바퀴다.

### 핵심 흐름

1. 로그인 후 GameScene에 들어왔을 때 오늘 받을 보상이 있으면 출석 창(`UI_AttendancePopup`)이 자동으로 열린다.
2. 언제든 HUD의 출석 버튼(`AttendanceButton`)으로 창을 열 수 있다.
3. 창에는 1일차부터 7일차까지의 칸과 칸마다 받을 보상이 보인다.
4. 오늘 받을 칸에서 「보상 수령」을 누르면 보상을 받고, 그 칸에 체크가 표시된다.
5. 하루에 한 번만 받을 수 있다. 7일차를 받으면 다음 날 1일차로 돌아간다.

### 보상

| 일차 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 10 젬 | 20 젬 | 1,000,000 골드 | 50 젬 | 100 젬 | 500 젬 | 1000 젬 |

## 2. 사용자 스토리

| # | 사용자 스토리 | 인수 조건 |
| --- | --- | --- |
| US-1 | 플레이어로서, 게임에 들어왔을 때 받을 출석 보상이 있으면 바로 알고 싶다. | 로그인 후 GameScene에 들어왔을 때 받을 수 있는 상태이면 출석 창이 한 번 자동으로 열린다. 받지 않고 닫으면 다시 열리지 않는다. |
| US-2 | 플레이어로서, 원할 때 출석 창을 열어 진행 상황을 보고 싶다. | HUD의 출석 버튼을 누르면 출석 창이 열린다. 창은 열 때마다 최신 상태를 보여 준다. |
| US-3 | 플레이어로서, 7일 동안 무엇을 받는지 미리 보고 싶다. | 칸마다 `N일차`, 보상 아이콘(골드·젬), 줄임 표기 금액이 보인다. |
| US-4 | 플레이어로서, 오늘의 보상을 받고 싶다. | 오늘 받을 칸이 강조되고, 「보상 수령」을 누르면 재화가 지급되며 그 칸에 체크가 표시된다. |
| US-5 | 플레이어로서, 오늘 이미 받았다면 그 사실을 알고 싶다. | 「보상 수령」 버튼이 비활성화되고 "내일 다시 와 주세요."가 보인다. |
| US-6 | 플레이어로서, 며칠 쉬어도 진행도를 잃고 싶지 않다. | 하루 이상 빠져도 다음 접속 때 이어서 다음 칸을 받는다. |
| US-7 | 플레이어로서, 7일을 다 채운 뒤에도 계속 출석 보상을 받고 싶다. | 7일차를 받은 날에는 체크 7개가 모두 보이고, 다음 날 체크가 지워진 채 1일차를 받을 수 있다. |
| US-8 | 플레이어로서, 계정마다 출석 기록이 따로 남기를 원한다. | 출석 기록은 로그인한 이메일마다 따로 저장되고, 다시 로그인해도 이어진다. |

## 3. 기술 결정

각 결정은 ADR 형식(Context / Decision / Alternatives / Consequences)으로 적는다.

### ADR-1. 출석 도메인 구조: 엔티티 중심 (A안)

- **Context**: 출석은 저장되고 화면에 보이는 아웃게임 데이터이므로 `.claude/rules/outgame.md`의 계층 구조(UseCase / Manager / Domain / Repository + UI)를 따라야 한다. 이 규칙은 "게임 규칙은 4.Domain에 둔다", "엔티티 상태는 `Try~` 메서드로만 바뀐다", "Repository는 저장 형식 변환만 하고 규칙을 판단하지 않는다"를 요구한다. 같은 구조로 만든 업그레이드(`Upgrade` / `IReadOnlyUpgrade` / `UpgradeManager`)가 이미 있다. 나중에는 게임 서버가 날짜와 수령을 판정하게 바꿀 수 있어야 한다.
- **Decision**: `Attendance` 엔티티(class)가 상태(`ClaimedCount`, `LastClaimDate`)와 보상표를 함께 들고, 출석 규칙을 모두 맡는다. 오늘 날짜는 매개변수로 받는다.
  - `CanClaim(today)`, `GetSlotState(day, today)`, `TryClaim(today, out Currency reward)`
  - 밖에는 `IReadOnlyAttendance`로 넘겨, 상태는 `AttendanceManager`만 바꾸게 한다.
  - `AttendanceManager`는 엔티티와 `IClock`을 들고, `_clock.Today`를 넘겨 판정한다. 수령 후에는 저장하고 `OnAttendanceChanged(IReadOnlyAttendance)`로 알린다.
- **Alternatives**:
  - B안(값 객체 `AttendanceRecord` + 정적 순수 규칙 `AttendanceRule`): 테스트가 가장 짧고, 판정을 서버로 옮길 때 매니저의 호출 두 곳만 고치면 된다. 하지만 규칙을 static 클래스에 두는 모양이 이 코드베이스에 처음 나온다.
  - C안(`IAttendanceService` 뒤에 판정과 저장을 함께 숨김, `IAuthService`와 같은 모양): 서버 전환은 구현체 한 줄 교체로 가장 쉽다. 하지만 Repository 계층이 규칙을 판단하게 되어 `outgame.md`를 어긴다. 규칙이 `PlayerPrefs`와 `DateTime.Now`에 묶여 EditMode로 테스트하기도 어렵다.
- **Consequences**:
  - 업그레이드와 같은 모양이라 읽고 유지하기 쉽고, 규칙은 `UpgradeTests`처럼 엔티티를 만들어 날짜만 넘기면 테스트할 수 있다.
  - 날짜의 출처만 서버로 바꾸는 일은 `IClock` 구현체 교체로 끝난다. 판정 자체를 서버로 옮길 때는 `AttendanceManager`의 수령·조회 부분을 서버 호출로 고쳐야 한다(B·C안보다 고칠 곳이 많다).

### ADR-2. 누적 출석 방식

- **Context**: 기능 정의서에는 "하루에 한 번 출석하면 보상을 받는다"만 있고, 하루 이상 빠졌을 때의 규칙이 없다. 캐주얼 클리커는 쉬었다가 돌아오는 플레이어가 많다.
- **Decision**: 누적 출석으로 한다. 빠진 날이 있어도 진행도를 유지하고 다음 칸을 받는다. 예: 3일차까지 받고 이틀 쉬면 4일차를 받는다.
- **Alternatives**:
  - 연속 출석: 하루라도 빠지면 1일차로 돌아간다. 매일 들어오게 만드는 힘은 크지만, 복귀한 플레이어가 진행도를 잃어 의욕이 꺾인다.
  - 달력 방식: 빠진 날의 칸은 받지 못한 채 지나간다. 날짜별로 칸을 매핑해야 해서 상태와 규칙이 복잡해진다.
- **Consequences**: 규칙이 "마지막으로 받은 날짜가 오늘보다 앞이면 다음 칸을 받는다" 하나로 줄어든다. 저장할 값도 두 개면 된다(ADR-6). 연속 출석 보너스나 빠진 날 보충 같은 기능은 만들지 않는다.

### ADR-3. 하루의 기준과 시계 추상화(`IClock`)

- **Context**: "하루에 한 번"을 판정하려면 날이 바뀌는 기준이 필요하다. 지금은 서버가 없고 저장도 로컬(`PlayerPrefs`)이다. 테스트에서는 "다음 날"이나 "8일째"를 흉내 낼 수 있어야 한다.
- **Decision**:
  - 기기 현지 시각 자정에 날이 바뀐다. 시각은 버리고 날짜(`DateTime.Date`)로만 비교한다.
  - 오늘 날짜는 `IClock`(4.Domain)으로 받는다. 구현체 `LocalClock`(5.Repository)은 `DateTime.Now.Date`를 돌려준다. 엔티티는 `IClock`도 모르고 날짜 값만 받는다.
  - 오늘이 마지막으로 받은 날짜보다 뒤일 때만 받을 수 있다. 기기 시계가 과거로 가 있으면 받을 수 없다.
- **Alternatives**:
  - UTC 자정: 모든 플레이어가 같은 순간에 날이 바뀌지만, 한국에서는 오전 9시에 바뀌어 혼란스럽다.
  - 서버 시각: 시계 조작을 막을 수 있지만 지금은 서버가 없다.
  - `DateTime.Now`를 직접 호출: 코드는 짧지만 테스트와 서버 전환이 어려워진다.
- **Consequences**: 시계를 되돌리는 꼼수(같은 날 여러 번 받기)는 막는다. 시계를 앞으로 돌리는 조작은 로컬 저장만으로는 막을 수 없으며, 서버 저장으로 옮길 때 `IClock` 구현체를 바꿔 해결한다.

### ADR-4. 7일 한 바퀴 이후의 초기화 시점

- **Context**: 기능 정의서에 "7일이 한 바퀴다"라고 되어 있다. 7일차를 받은 뒤 언제 체크를 지우고 1일차로 돌아갈지 정해야 한다.
- **Decision**: 7일차를 받은 날에는 체크 7개를 모두 보여 준다. 다음 날(오늘이 마지막으로 받은 날짜보다 뒤) 다음 칸을 1일차로 계산하고 체크를 모두 지운 상태로 보여 준다. 바퀴 넘김은 저장하지 않고 엔티티가 계산한다.
- **Alternatives**:
  - 7일차를 받는 순간 바로 초기화: 마지막 칸을 받은 날 체크가 사라져 다 받았다는 성취감이 없다.
  - 7일차를 매일 반복 지급, 또는 7일 후 종료: "한 바퀴"라는 기능 정의와 맞지 않는다.
- **Consequences**: `ClaimedCount`가 7이고 오늘이 마지막으로 받은 날짜보다 뒤일 때 다음 칸이 1일차가 되는 경우를 엔티티가 처리해야 한다. 이 경우를 EditMode 테스트로 확인한다.

### ADR-5. 보상 기획 값을 SO 테이블로 관리

- **Context**: 일차별 보상(10 젬, 20 젬, 1,000,000 골드, 50 젬, 100 젬, 500 젬, 1000 젬)은 기획 값이라 바뀔 수 있다. 프리팹 텍스트에는 다른 임시 값이 들어 있다. `outgame.md`는 기획 값을 Spec과 SO 테이블에 두고 코드는 읽기만 하라고 정한다.
- **Decision**: `AttendanceRewardSpec`(재화 종류와 금액) 7줄을 `AttendanceRewardTableSO`에 담고, 에셋은 `Assets/07_Data/AttendanceRewardTable.asset`에 둔다. 칸의 텍스트와 아이콘은 이 테이블로 채운다. 테이블이 정확히 7줄이 아니거나, 금액이 0 이하이거나, 골드·젬이 아닌 종류가 있으면 예외로 알린다.
- **Alternatives**:
  - 프리팹 텍스트나 코드 상수에 값을 둠: 화면에 보이는 값과 실제 지급액이 따로 놀 수 있고, 기획자가 값을 고치기 어렵다.
- **Consequences**: 금액은 에셋에서만 고치면 된다. `UpgradeSpecTableSO`와 같은 방식이다. 잘못된 테이블은 실행 초기에 바로 드러난다.

### ADR-6. 저장 형식 (받은 칸 수 + 마지막으로 받은 날짜)

- **Context**: 출석 상태를 계정마다 저장해야 한다. 재화와 업그레이드는 키 앞에 이메일을 붙여 `PlayerPrefs`에 저장하고, 나중에 게임 서버로 옮길 예정이다.
- **Decision**: 계정마다 두 값만 저장한다.
  - `{email}_Attendance_ClaimedCount`: int 0~7
  - `{email}_Attendance_LastClaimDate`: `yyyy-MM-dd`(InvariantCulture). 기록이 없으면 빈 문자열
  - `IAttendanceRepository`(4.Domain)를 `PlayerPrefsAttendanceRepository`(5.Repository)가 구현한다. 날짜를 해석할 수 없으면 기록이 없는 것으로 돌려주고, `ClaimedCount`의 범위 보정은 매니저가 한다.
- **Alternatives**:
  - 칸마다 받았는지 저장하는 플래그 7개: "3일차는 받았는데 2일차는 안 받음" 같은 있을 수 없는 상태가 생길 수 있다.
  - `DateTime` 전체나 기기 문화권 형식으로 저장: 하루 단위 비교에 시각은 필요 없고, 기기 언어 설정에 따라 형식이 달라질 수 있다.
- **Consequences**: 누적 출석(ADR-2) 덕분에 받은 칸 수만으로 모든 칸의 상태를 계산할 수 있다. 저장소를 인터페이스로 두어, 서버로 옮길 때 매니저 `Awake`의 `new` 한 줄만 바꾸면 된다.

### ADR-7. 보상 수령 순서 (출석 기록 먼저, 재화 지급 나중)

- **Context**: 「보상 수령」은 출석과 재화, 두 도메인을 함께 바꾼다. `outgame.md`에 따라 매니저끼리 서로 부르지 않고 유스케이스로 묶어야 한다. `PlayerPrefs`에는 트랜잭션이 없어서, 두 저장 사이에 앱이 꺼지면 하나만 저장될 수 있다.
- **Decision**: `ClaimAttendanceUseCase`가 `CanExecute()` / `Execute()`로 다음 순서를 지킨다.
  1. `AttendanceManager.TryClaim(out Currency reward)`: 다시 확인한 뒤 출석 기록을 저장한다.
  2. `CurrencyManager.Add(reward)`: 재화를 지급한다.
- **Alternatives**:
  - 재화를 먼저 지급: 중간에 끊기면 기록이 남지 않아 같은 날 또 받을 수 있다. 앱을 강제 종료하는 꼼수로 악용될 수 있다.
  - 두 저장을 하나로 묶는 트랜잭션: 지금의 `PlayerPrefs` 구조에서는 지나치게 무겁다.
- **Consequences**: 중복 지급은 일어나지 않는다. 드물게 기록만 남고 보상을 못 받을 수 있다(플레이어 손해). 서버 저장으로 옮길 때 서버에서 한 번에 처리해 해결한다. `PurchaseUpgradeUseCase`와 같은 모양이다.

### ADR-8. 출석 창 열기와 자동 열기를 `UI_AttendanceButton`이 맡음

- **Context**: 로그인 후 GameScene에 들어왔을 때 받을 수 있는 상태이면 출석 창이 자동으로 열려야 한다. 매니저는 UI를 몰라야 한다. `UI_AttendancePopup`은 씬에 비활성 상태로 놓여 있어서, 열리기 전에는 그 `Start`가 실행되지 않는다.
- **Decision**: HUD의 `AttendanceButton`에 항상 켜져 있는 `UI_AttendanceButton`을 붙인다.
  - 버튼을 누르면 팝업을 켠다.
  - `Start`에서 `AttendanceManager.CanClaim`이 참이면 팝업을 한 번 켠다.
  - 칸과 버튼의 표시는 `UI_AttendancePopup`과 `UI_AttendanceSlot` ×7이 맡는다. 팝업은 켜질 때마다 상태를 다시 그리고, `OnAttendanceChanged`를 구독해 수령 직후 갱신한다.
- **Alternatives**:
  - 매니저가 창을 열게 함: 매니저가 UI를 알게 되어 규칙을 어긴다.
  - 팝업의 `Start`에서 자동 열기 확인: 팝업이 비활성이라 실행되지 않는다.
  - 팝업을 활성 상태로 두고 스스로 숨김: 씬 배치를 바꿔야 하고, 열기와 닫기 흐름이 헷갈린다.
- **Consequences**: 자동 열기는 GameScene에 들어올 때(로그인할 때마다) 한 번만 확인한다. 받지 않고 닫으면 다시 열리지 않는다. UI 스크립트가 `UI_AttendanceButton`, `UI_AttendancePopup`, `UI_AttendanceSlot` 세 개가 된다(`spec-fixed.md`의 파일 구성에 반영).

## 4. Out of Scope

- HUD 출석 버튼의 알림 점
- 창을 열어 둔 채 자정이 지날 때 실시간으로 갱신하기
- 출석 보상에 골드·젬 외의 재화(`Ruby`) 쓰기
- 연속 출석 보너스, 빠진 날 보충(복구) 기능
- 기기 시계를 앞으로 돌리는 조작 막기 (서버 저장으로 옮길 때 다룬다)
- 게임 서버 저장 (지금은 `PlayerPrefs`)
- PlayMode 자동 테스트 (매니저·UI는 Play로 직접 확인한다)

## 5. 용어 정의

| 용어 | 코드 이름 | 뜻 |
| --- | --- | --- |
| 출석 | `Attendance` | 하루에 한 번 보상을 받는 기록. 출석 규칙을 가진 엔티티 |
| 출석 매니저 | `AttendanceManager` | 출석 데이터를 불러오고, 수령을 기록하고, 바뀌면 `OnAttendanceChanged`로 알리는 매니저 |
| 보상 수령 | `ClaimAttendanceUseCase` | 출석 기록과 재화 지급을 정해진 순서로 묶은 유스케이스 |
| 칸 / 일차 | `UI_AttendanceSlot` | 출석 창의 1~7일차 한 칸 |
| 출석 창 | `UI_AttendancePopup` | 7칸과 「보상 수령」 버튼을 보여 주는 팝업. 씬에 비활성 상태로 놓여 있다 |
| 출석 버튼 | `UI_AttendanceButton` | HUD의 `AttendanceButton`에 붙어 항상 켜져 있으며, 누르면 출석 창을 열고 게임 시작 때 받을 보상이 있으면 자동으로 연다 |
| 보상표 | `AttendanceRewardTableSO`, `AttendanceRewardSpec` | 일차별 보상(재화 종류와 금액) 7줄 |
| 받은 칸 수 | `ClaimedCount` | 이번 바퀴에서 받은 칸 수 (0~7) |
| 마지막으로 받은 날짜 | `LastClaimDate` | 마지막으로 보상을 받은 날짜 (`yyyy-MM-dd`) |
| 바퀴 | | 1일차부터 7일차까지 한 번 도는 것 |
| 누적 출석 | | 빠진 날이 있어도 진행도를 유지하고 다음 칸을 받는 방식 |
| 하루 | `IClock` | 기기 현지 시각 자정에 바뀌는 날짜 단위 |
| 재화 | `Currency`, `CurrencyType.Gold`, `CurrencyType.Gem` | 출석 보상으로 받는 골드·젬 |
