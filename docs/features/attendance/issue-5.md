# 이슈 5. 7일을 채우면 1일차부터 다시 받기

- 근거 문서: `issues.md`의 이슈 5, `prd.md`(ADR-4), `spec-fixed.md`
- 상태: Green 완료
- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

## 시그니처

이 이슈는 새 클래스·메서드를 더하지 않는다. 이슈 1~3에서 정한 `Attendance`의 멤버(`DayCount`, `ClaimedCount`, `LastClaimDate`, 생성자 두 개, `GetReward`, `CanClaim`, `GetSlotState`, `TryClaim`)와 `IReadOnlyAttendance`의 모양은 바뀌지 않는다. 바뀌는 것은 `GetSlotState`와 `TryClaim`의 동작뿐이다(아래 "바뀌는 동작").

| 파일 | 종류 | 새로 만듦·고침 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | class (엔티티) | 고침 (동작만, 선언은 그대로) |

### 바뀌는 동작

- "바퀴 넘김 상태"를 `ClaimedCount == 7`이고 오늘 > `LastClaimDate`인 상태로 정한다. 저장하지 않고 그때그때 계산한다(ADR-4).
- `GetSlotState(day, today)`: 바퀴 넘김 상태이면 1일차는 `Ready`, 2~7일차는 `Locked`이다(`Claimed`인 칸이 없다). 그 밖에는 이슈 2~4와 같다.
- `TryClaim(today, out reward)`: 바퀴 넘김 상태이면 1일차 보상을 `reward`로 돌려주고 `ClaimedCount`를 1로, `LastClaimDate`를 오늘로 한다(`_rewards[7]`을 읽지 않는다). 그 밖에는 이슈 2~4와 같다.
- `CanClaim`은 바뀌지 않는다(오늘 > `LastClaimDate`이면 참).
- `ClaimedCount` 7이고 `LastClaimDate`가 오늘이거나 미래이면 바퀴 넘김 상태가 아니다. 7칸 모두 `Claimed`이고 받을 수 없다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance.CanClaim` | `ClaimedCount` 7이고 오늘이 `LastClaimDate` 이하 | `false` |
| `Attendance.TryClaim` | `ClaimedCount` 7이고 오늘이 `LastClaimDate` 이하 | `false`, `reward`는 비어 있고(`IsZero`) 상태 그대로 |
| `Attendance.TryClaim` | `ClaimedCount` 7이고 오늘 > `LastClaimDate` | 예외 없이 `true` (이전에는 `IndexOutOfRangeException`이 났다) |

### 정하면서 내린 판단

- 이슈 3의 「STOP 해소」 메모에 따라, `ClaimedCount` 7이고 오늘 > `LastClaimDate`인 `TryClaim`이 예외 없이 1일차 보상(10 젬)을 돌려주고 `ClaimedCount`가 1이 되는지를 시나리오에 넣었다(이슈의 넷째 완료 조건과 같은 상태라 그 시나리오로 대신한다). 같은 상태의 `CanClaim`·`GetSlotState`도 함께 다룬다.
- `ClaimedCount` 7이고 `LastClaimDate`가 내일(시계가 과거로 감)이면 받을 수 없고 상태가 바뀌지 않는 경계를 넣었다. 이때 칸 상태는 바퀴 넘김 상태가 아니므로 7칸 모두 `Claimed`로 본다.
- "어제 7일차까지 받은 출석"은 생성자 `Attendance(rewardSpecs, 7, Yesterday)`로 만든다. "어제 6일차까지 받은 출석에서 7일차를 받은 날"은 `Attendance(rewardSpecs, 6, Yesterday)`에서 오늘 `TryClaim`해 만든다.
- 이슈 1~4의 시나리오와 겹치지 않게, `ClaimedCount` 7이 걸린 시나리오만 새로 쓴다. 기존에 있는 "`ClaimedCount` 7, `LastClaimDate` 오늘로 만들면 `ClaimedCount`는 7"(이슈 3)은 다시 넣지 않았다.

## 테스트 시나리오

새 시나리오는 같은 테스트 파일에 더한다. 「(이미 동작)」은 지금 코드로도 통과할 시나리오다.

### 정상
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 6, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `true`를 돌려준다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 6, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `reward`는 7일차 보상 1000 젬이다 (이미 동작)
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 6, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `ClaimedCount`는 7이 된다 (이미 동작)
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 6, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`한 뒤 같은 날 1~7일차를 물으면 모두 `Claimed`이다 (이미 동작)
- [x] [정상] `Attendance.CanClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 물으면 받을 수 있다(`true`) (이미 동작)
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 1일차를 물으면 `Ready`이다
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 2~7일차를 물으면 모두 `Locked`이다
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 예외 없이 `true`를 돌려준다
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `reward`는 1일차 보상 10 젬이다
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `ClaimedCount`는 1이 된다
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하면 `LastClaimDate`는 오늘이 된다
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`한 뒤 같은 날 1일차를 물으면 `Claimed`이다
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`한 뒤 같은 날 2~7일차를 물으면 모두 `Locked`이다
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하고 다음 날 `TryClaim`하면 `reward`는 2일차 보상 20 젬이다
- [x] [정상] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`하고 다음 날 `TryClaim`하면 `ClaimedCount`는 2가 된다

### 경계
- [x] [경계] `Attendance.CanClaim` — `ClaimedCount` 7, `LastClaimDate` 오늘인 출석(7일차를 받은 날)에서 오늘 물으면 받을 수 없다(`false`) (이미 동작)
- [x] [경계] `Attendance.GetSlotState` — `ClaimedCount` 7, `LastClaimDate` 오늘로 만든 출석에서 오늘 1~7일차를 물으면 모두 `Claimed`이다 (이미 동작)
- [x] [경계] `Attendance.GetSlotState` — `ClaimedCount` 7, `LastClaimDate`에 어제 밤 11시 59분을 넘겨 만든 출석에서 오늘 자정으로 1일차를 물으면 `Ready`이다
- [x] [경계] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 3일 전인 출석에서 오늘 `TryClaim`하면 `reward`는 1일차 보상 10 젬이다
- [x] [경계] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 3일 전인 출석에서 오늘 `TryClaim`하면 `ClaimedCount`는 1이 된다
- [x] [경계] `Attendance.CanClaim` — `ClaimedCount` 7, `LastClaimDate`가 내일(시계가 과거로 감)인 출석에서 오늘 물으면 받을 수 없다(`false`) (이미 동작)
- [x] [경계] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate`가 내일인 출석에서 오늘 `TryClaim`하면 `false`를 돌려준다 (이미 동작)
- [x] [경계] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate`가 내일인 출석에서 오늘 `TryClaim`하면 `reward`는 금액 0(`IsZero`)이다 (이미 동작)
- [x] [경계] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate`가 내일인 출석에서 오늘 `TryClaim`해도 `ClaimedCount`는 7 그대로이다 (이미 동작)
- [x] [경계] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate`가 내일인 출석에서 오늘 `TryClaim`해도 `LastClaimDate`는 내일 그대로이다 (이미 동작)
- [x] [경계] `Attendance.GetSlotState` — `ClaimedCount` 7, `LastClaimDate`가 내일인 출석에서 오늘 1~7일차를 물으면 모두 `Claimed`이다 (이미 동작)

### 예외
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 오늘인 출석에서 오늘 `TryClaim`하면 `false`를 돌려준다 (이미 동작)
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 오늘인 출석에서 오늘 `TryClaim`해도 `ClaimedCount`는 7 그대로이다 (이미 동작)
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`한 뒤 같은 날 다시 `TryClaim`하면 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`한 뒤 같은 날 다시 `TryClaim`하면 `reward`는 금액 0(`IsZero`)이다
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 7, `LastClaimDate` 어제인 출석에서 오늘 `TryClaim`한 뒤 같은 날 다시 `TryClaim`해도 `ClaimedCount`는 1 그대로이다

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 어제 6일차까지 받은 출석, When 오늘 `TryClaim`하면, Then 7일차 보상(1000 젬)을 돌려주고 `ClaimedCount`는 7이며, 같은 날 칸 상태는 7칸 모두 "받은 칸"이다. | [정상] `TryClaim` — 6, 어제 `true` / [정상] `TryClaim` — 7일차 1000 젬 / [정상] `TryClaim` — `ClaimedCount` 7 / [정상] `GetSlotState` — 같은 날 1~7일차 `Claimed` |
| Given 7일차까지 받은 날과 같은 날, When 받을 수 있는지 물으면, Then 받을 수 없다. | [경계] `CanClaim` — 7, 오늘 `false` |
| Given 어제 7일차까지 받은 출석, When 오늘 칸 상태를 보면, Then 1일차가 "오늘 받을 칸", 2~7일차는 "아직 먼 칸"이다. | [정상] `GetSlotState` — 7, 어제 1일차 `Ready` / [정상] `GetSlotState` — 7, 어제 2~7일차 `Locked` |
| Given 어제 7일차까지 받은 출석, When 오늘 `TryClaim`하면, Then 1일차 보상(10 젬)을 돌려주고 `ClaimedCount`는 1이다. | [정상] `TryClaim` — 7, 어제 `true`(예외 없음) / [정상] `TryClaim` — 10 젬 / [정상] `TryClaim` — `ClaimedCount` 1 |
| (이슈 3에서 넘어온 위험) `ClaimedCount` 7, 오늘 > `LastClaimDate`에서 `TryClaim`이 `_rewards[7]`을 읽지 않는다 | [정상] `TryClaim` — 7, 어제 `true`(예외 없음) / [경계] `TryClaim` — 7, 3일 전 10 젬·`ClaimedCount` 1 |
| (시그니처에서 추가: 같은 상태의 `CanClaim`) | [정상] `CanClaim` — 7, 어제 `true` |
| (시그니처에서 추가: 시계가 과거로 감) | [경계] `CanClaim` — 7, 내일 `false` / [경계] `TryClaim` — 7, 내일 `false`·`IsZero`·`ClaimedCount` 7·`LastClaimDate` 내일 / [경계] `GetSlotState` — 7, 내일 1~7일차 `Claimed` |
| (시그니처에서 추가: 바퀴 넘김 뒤 상태) | [정상] `TryClaim` — `LastClaimDate` 오늘 / [정상] `GetSlotState` — 수령 뒤 1일차 `Claimed`, 2~7일차 `Locked` / [정상] `TryClaim` — 다음 날 20 젬·`ClaimedCount` 2 / [경계] `GetSlotState` — 어제 밤 11시 59분, 오늘 자정 1일차 `Ready` / [예외] `TryClaim` — 수령 뒤 같은 날 다시 `false`·`IsZero`·`ClaimedCount` 1 |
| (시그니처에서 추가: 7일차를 받은 날) | [경계] `GetSlotState` — 7, 오늘 1~7일차 `Claimed` / [예외] `TryClaim` — 7, 오늘 `false`·`ClaimedCount` 7 |

## Play로 확인

- [x] Given `ClaimedCount` 6, `LastClaimDate` 어제로 바꾼 상태, When 7일차를 받으면, Then HUD 젬이 1000 늘고 체크 7개가 모두 보이며 버튼이 꺼진다.
- [x] Given 위 상태에서 `LastClaimDate`를 어제로 바꾼 뒤, When 게임에 다시 들어와 창을 열면, Then 체크가 모두 지워지고 1일차가 "오늘 받을 칸"이며, 받으면 HUD 젬이 10 는다.
