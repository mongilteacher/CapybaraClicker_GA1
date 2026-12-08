# 이슈 4. 다음 날 이어서 다음 칸 받기

- 근거 문서: `issues.md`의 이슈 4, `prd.md`, `spec-fixed.md`
- 상태: Green 완료
- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

## 시그니처

이 이슈는 새 클래스·메서드를 더하지 않는다. 이슈 1~3에서 정한 `Attendance`의 멤버(`DayCount`, `ClaimedCount`, `LastClaimDate`, 생성자 두 개, `GetReward`, `CanClaim`, `GetSlotState`, `TryClaim`)와 `IReadOnlyAttendance`는 바뀌지 않는다. 이슈 4는 이 멤버들이 날짜를 바꿔 가며(다음 날, 며칠 뒤, 시계가 과거로 감) 규칙대로 움직이는지 확인한다.

| 파일 | 종류 | 새로 만듦·고침 |
| --- | --- | --- |
| (없음) | | 바뀌는 파일 없음 |

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance.CanClaim` | today가 `LastClaimDate` 이하(같은 날 또는 `LastClaimDate`가 미래) | `false` |
| `Attendance.TryClaim` | today가 `LastClaimDate` 이하 | `false`, `reward`는 비어 있고(`IsZero`) 상태 그대로 |

### 정하면서 내린 판단

- 현재 `Attendance.CanClaim`은 이미 "today의 날짜 > `LastClaimDate`일 때만 참"이고, `TryClaim`은 `ClaimedCount`번째 줄을 돌려준 뒤 `ClaimedCount`를 올린다. 그래서 이 이슈의 시나리오는 구현을 더하지 않아도 통과할 것이며, 해당 줄 끝에 「(이미 동작)」을 붙였다.
- `ClaimedCount`가 7이고 오늘 > `LastClaimDate`인 상태(바퀴 넘김)는 이슈 5의 몫이다(이슈 3의 STOP 해소 메모 참고). 이 이슈의 시나리오는 `ClaimedCount` 6 이하에서 시작하는 것만 쓴다.
- "며칠 전", "내일", "일주일 뒤"는 테스트가 정한 오늘(`Today`)에서 날짜를 더하고 빼서 만든다.

## 테스트 시나리오

기존 시나리오(이슈 1~3)는 한 번도 안 받음, 오늘 받음, `ClaimedCount` 3에 `LastClaimDate` 어제로 만든 상태의 상태·`CanClaim`까지만 다룬다. 아래는 그것과 겹치지 않는, 다음 날·며칠 뒤의 `TryClaim` 진행과 시계가 과거로 간 경우다.

### 정상
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `true`를 돌려준다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `reward`는 2일차 보상 20 젬이다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `ClaimedCount`는 2가 된다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `LastClaimDate`는 오늘이 된다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 3, `LastClaimDate` 3일 전인 출석에서 오늘 `TryClaim`하면 `true`를 돌려준다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 3, `LastClaimDate` 3일 전인 출석에서 오늘 `TryClaim`하면 `reward`는 4일차 보상 50 젬이다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 3, `LastClaimDate` 3일 전인 출석에서 오늘 `TryClaim`하면 `ClaimedCount`는 4가 된다(빠진 날은 넘어가고 진행도는 그대로) (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 2, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `reward`는 3일차 보상 1,000,000 골드(`CurrencyType.Gold`)이다 (이미 동작)

### 경계
- [x] [경계] `Attendance.CanClaim` — `ClaimedCount` 1, `LastClaimDate`에 어제 밤 11시 59분을 넘겨 만든 출석에서 오늘 자정(00:00)으로 물으면 받을 수 있다(`true`) (이미 동작)
- [x] [경계] `Attendance.TryClaim` — `ClaimedCount` 5, `LastClaimDate` 어제인 출석(7일차 직전까지의 진행 중 마지막 6일차 받기)에서 오늘 `TryClaim`하면 `reward`는 6일차 보상 500 젬이다 (이미 동작)
- [x] [경계] `Attendance.TryClaim` — `ClaimedCount` 5, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `ClaimedCount`는 6이 된다 (이미 동작)
- [x] [경계] `Attendance.CanClaim` — `ClaimedCount` 1, `LastClaimDate`가 내일(오늘보다 딱 하루 뒤)인 출석에서 오늘 물으면 받을 수 없다(`false`) (이미 동작)

### 예외
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate`가 내일인 출석(기기 시계가 과거로 감)에서 오늘 `TryClaim`하면 `false`를 돌려준다 (이미 동작)
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate`가 내일인 출석에서 오늘 `TryClaim`하면 `reward`는 금액 0(`IsZero`)이다 (이미 동작)
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate`가 내일인 출석에서 오늘 `TryClaim`해도 `ClaimedCount`는 1 그대로이다 (이미 동작)
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate`가 내일인 출석에서 오늘 `TryClaim`해도 `LastClaimDate`는 내일 그대로이다 (이미 동작)
- [x] [예외] `Attendance.GetSlotState` — `ClaimedCount` 1, `LastClaimDate`가 내일인 출석에서 오늘 1~7일차를 모두 물어도 `Ready`인 칸이 없다 (이미 동작)
- [x] [예외] `Attendance.CanClaim` — `ClaimedCount` 1, `LastClaimDate`가 일주일 뒤인 출석에서 오늘 물으면 받을 수 없다(`false`) (이미 동작)

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 어제 1일차를 받은 출석, When 오늘 `TryClaim`하면, Then 성공하고 2일차 보상(20 젬)을 돌려주며 `ClaimedCount`는 2이다. | [정상] `TryClaim` — `true` / [정상] `TryClaim` — 20 젬 / [정상] `TryClaim` — `ClaimedCount` 2 |
| Given 3일 전에 3일차까지 받은 출석, When 오늘 `TryClaim`하면, Then 성공하고 4일차 보상(50 젬)을 돌려준다(빠진 날은 넘어가고 진행도는 그대로). | [정상] `TryClaim` — 3일 전 `true` / [정상] `TryClaim` — 50 젬 / [정상] `TryClaim` — `ClaimedCount` 4 |
| Given 2일차까지 받은 출석, When 다음 날 3일차를 받으면, Then 1,000,000 골드를 돌려준다. | [정상] `TryClaim` — 1,000,000 골드 |
| Given `LastClaimDate`가 내일인 출석(기기 시계가 과거로 감), When 오늘 받을 수 있는지 묻거나 `TryClaim`하면, Then 받을 수 없고 상태가 바뀌지 않는다. | [경계] `CanClaim` — 내일 `false` / [예외] `TryClaim` — `false` / [예외] `TryClaim` — `ClaimedCount` 그대로 / [예외] `TryClaim` — `LastClaimDate` 그대로 |
| (시그니처에서 추가) | [정상] `TryClaim` — `LastClaimDate` 오늘 / [경계] `CanClaim` — 어제 밤 11시 59분 / [경계] `TryClaim` — 6일차 500 젬 / [경계] `TryClaim` — `ClaimedCount` 6 / [예외] `TryClaim` — `reward` 금액 0 / [예외] `GetSlotState` — `Ready`인 칸 없음 / [예외] `CanClaim` — 일주일 뒤 `false` |

## Play로 확인

- [x] Given 1일차를 받은 뒤 `LastClaimDate` 키를 어제로 바꾼 상태, When 게임에 들어와 창을 열면, Then 1일차에 체크, 2일차가 "오늘 받을 칸"이고, 받으면 HUD 젬이 20 는다.
- [x] Given 2일차까지 받고 `LastClaimDate`를 어제로 바꾼 상태, When 3일차를 받으면, Then HUD 골드가 1,000,000 는다.
- [x] Given `LastClaimDate` 키를 내일로 바꾼 상태, When 창을 열면, Then `ClaimButton`이 꺼져 있고 "내일 다시 와 주세요."가 보인다.
