# 출석체크 확정 스펙

`spec-original.md`(기능 정의서)를 바탕으로 질문과 답을 거쳐 확정한 스펙이다.

## 출석 규칙

- **누적 출석**: 하루 이상 빠져도 진행도를 유지하고 다음 칸을 받는다. 예: 3일차까지 받고 이틀 쉬면 다음 접속 때 4일차를 받는다.
- **하루에 한 번**: 오늘 날짜가 마지막으로 받은 날짜보다 뒤일 때만 받을 수 있다.
- **하루의 기준**: 기기 현지 시각 자정에 날이 바뀐다. 날짜는 `IClock`으로 받아, 나중에 서버 시각으로 바꾸거나 테스트에서 날짜를 흉내 낼 수 있게 한다.
- **시계 되돌리기**: 기기 시계가 마지막으로 받은 날짜보다 과거이면 받을 수 없다. 시계를 앞으로 돌리는 조작은 서버 저장으로 옮길 때 막는다.
- **한 바퀴 뒤**: 7일차를 받은 날에는 체크 7개를 모두 보여 준다. 다음 날 창을 열면 체크가 모두 지워지고 1일차를 받을 수 있다.

## 보상

기획 값은 `Assets/07_Data/AttendanceRewardTable.asset`(`AttendanceRewardTableSO`)에 `AttendanceRewardSpec`(재화 종류와 금액) 7줄로 둔다.

| 일차 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 보상 | 10 젬 | 20 젬 | 1,000,000 골드 | 50 젬 | 100 젬 | 500 젬 | 1000 젬 |

- 테이블이 정확히 7줄이 아니거나, 금액이 0 이하이거나, 골드·젬이 아닌 종류가 있으면 매니저 `Awake`에서 예외로 알린다.

## 저장

`PlayerPrefs`에 계정(이메일)마다 두 값만 저장한다.

| 키 | 값 | 설명 |
| --- | --- | --- |
| `{email}_Attendance_ClaimedCount` | int 0~7 | 이번 바퀴에서 받은 칸 수 |
| `{email}_Attendance_LastClaimDate` | string `yyyy-MM-dd` (InvariantCulture) | 마지막으로 받은 날짜. 없으면 빈 문자열 |

- 칸마다 받았는지를 따로 저장하지 않는다. 1일차부터 차례로 받으므로 받은 칸 수만 있으면 된다.
- 바퀴 넘김은 저장하지 않고 계산한다. 받은 칸 수가 7이고 오늘이 마지막으로 받은 날짜보다 뒤이면, 다음에 받을 칸은 1일차다.
- 날짜를 해석할 수 없으면 저장소는 기록이 없는 것으로 돌려준다(0칸부터 시작). 받은 칸 수의 범위 보정은 매니저가 한다.

## 보상 수령 순서

`ClaimAttendanceUseCase`가 두 도메인을 정해진 순서로 바꾼다.

1. `AttendanceManager.TryClaim()`: 받을 수 있는지 다시 확인한 뒤, 출석 기록을 저장하고 받은 칸의 보상을 돌려준다.
2. `CurrencyManager.Add(보상)`: 재화를 지급하고 저장한다.

출석 기록을 먼저 저장한다. 중간에 끊기면 보상을 못 받는 쪽(플레이어 손해)이 되고, 중복 지급은 일어나지 않는다.

## 파일 구성

```
Assets/01_Script/Outgame/Attendance/
    2.UseCase/ClaimAttendanceUseCase.cs
    3.Manager/AttendanceManager.cs
    4.Domain/Attendance.cs
    4.Domain/AttendanceRewardSpec.cs
    4.Domain/AttendanceRewardTableSO.cs
    4.Domain/IAttendanceRepository.cs
    4.Domain/IClock.cs
    4.Domain/SlotState.cs
    5.Repository/PlayerPrefsAttendanceRepository.cs
    5.Repository/LocalClock.cs
Assets/01_Script/UI/Attendance/
    UI_AttendanceButton.cs
    UI_AttendancePopup.cs
    UI_AttendanceSlot.cs
Assets/01_Script/Tests/Editor/Attendance/
    AttendanceTests.cs
```

- 칸 상태는 `SlotState` enum(`4.Domain/SlotState.cs`)으로 나타내고, `Attendance.GetSlotState(day, today)`가 돌려준다.
  - `Claimed`: 받은 칸 (UI: `DoneCover`·`Check`)
  - `Ready`: 오늘 받을 칸 (UI: `ReadyBg`·`Highlight`·`Sparkle`)
  - `Locked`: 아직 먼 칸
- 출석 규칙은 모두 `Attendance`(엔티티)에 두고, 오늘 날짜를 매개변수로 받는다.
- `AttendanceManager`는 `CanClaim`, `TryClaim`, `OnAttendanceChanged`를 제공하고 UI를 모른다.

## 화면 흐름

- **열기**: HUD의 `AttendanceButton`을 누르면 `UI_AttendancePopup`이 열린다. 버튼에 붙은 `UI_AttendanceButton`이 팝업을 켠다.
- **자동으로 열기**: 로그인 후 GameScene에 들어왔을 때 받을 수 있는 상태이면 창이 자동으로 한 번 열린다. `UI_AttendanceButton`의 `Start`에서 `AttendanceManager.CanClaim`으로 확인한다. 받지 않고 닫으면 다시 열리지 않는다.
  - 팝업은 씬에 비활성 상태로 놓여 있어 켜지기 전에는 `Start`가 실행되지 않는다. 그래서 자동 열기 확인은 팝업이 아니라 항상 켜져 있는 `UI_AttendanceButton`이 맡는다.
- **갱신**: `UI_AttendancePopup`은 켜질 때마다 상태를 다시 그리고, `OnAttendanceChanged`를 구독해 수령 직후 갱신한다.
- **닫기**: `CloseButton`으로 닫는다. 보상을 받은 뒤에도 창은 열어 둔다.
- **창을 열 때마다** 상태를 다시 계산한다. 창을 열어 둔 채 자정이 지나도 실시간으로 갱신하지 않으며, 수령 시 유스케이스가 다시 확인한다.

### 칸 표시

| 칸 상태 | 켜는 자식 |
| --- | --- |
| 받은 칸 | `DoneCover`, `Check`·`CheckIcon` |
| 오늘 받을 칸 | `ReadyBg`, `Highlight`, `Sparkle` |
| 아직 먼 칸 | 위 자식 모두 끔 |

- `Day`: `N일차`
- `Amount`: 금액을 `Currency.ToFormattedString()`(큰 숫자 줄임 표기)으로 적는다.
- `Coin`: 재화 종류에 따라 골드 아이콘 또는 젬 아이콘(`Assets/03_Sprite/UI/Icon/UI_ic_gem.png`)으로 바꾼다.

### 「보상 수령」 버튼과 메시지

| 상태 | `ClaimButton` | `MessageText` |
| --- | --- | --- |
| 받을 수 있음 | 켬 | 오늘 출석 보상을 받으세요. |
| 오늘 이미 받음 | `interactable = false` | 내일 다시 와 주세요. |

## 만들지 않는 것

- HUD 버튼의 알림 점
- 창을 열어 둔 채 자정이 지날 때 실시간으로 갱신하기
- 출석 보상에 골드·젬 외의 재화(`Ruby`) 쓰기

## 검증

- **EditMode 테스트** (`AttendanceTests`): `Attendance` 규칙을 날짜를 바꿔 가며 검사한다.
  - 기록이 없으면 1일차를 받을 수 있다.
  - 받은 날에는 다시 받을 수 없고, 다음 날에는 받을 수 있다.
  - 며칠을 빠뜨려도 다음 칸을 받는다.
  - 7일차를 받은 날에는 체크가 7개이고, 다음 날 1일차로 돌아간다.
  - 기기 시계가 마지막으로 받은 날짜보다 과거이면 받을 수 없다.
  - 보상표가 7줄이 아니거나, 금액이 0 이하이거나, 골드·젬이 아닌 종류이면 예외가 난다.
- **Play로 직접 확인**: 매니저, 유스케이스, UI, `UI_AttendanceButton`의 자동으로 열리는 동작은 Unity Editor에서 확인한다. 다음 날은 `LastClaimDate` 키를 바꿔 흉내 낸다.
