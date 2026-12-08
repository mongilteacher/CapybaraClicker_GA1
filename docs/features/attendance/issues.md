# 출석체크 이슈 분해

`prd.md`를 기반으로 수직 슬라이싱 원칙에 따라 나눈 이슈다.

- 이슈 하나가 Domain부터 UI까지 필요한 만큼만 관통하며, 끝나면 화면에서 보여 줄 수 있는 동작이 하나 생긴다.
- 이슈는 앞 이슈의 결과를 쓰는 순서로 놓았다. 위에서부터 차례로 진행한다.
- 완료 조건은 Given-When-Then으로 적는다. **EditMode 테스트**는 `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`에서 확인하고, 테스트로 확인할 수 없는 것은 **Play로 확인**에 따로 적는다.

| # | 제목 | 화면에서 보여 줄 수 있는 동작 | 앞 이슈 |
| --- | --- | --- | --- |
| 1 | 출석 창을 열어 7일치 보상 보기 | HUD 버튼으로 창을 열고 닫으며, 7칸의 일차·아이콘·금액을 본다 | 없음 |
| 2 | 오늘의 출석 보상 받기 | 1일차를 받으면 재화가 늘고 체크가 찍히며, 같은 날 다시 받을 수 없다 | 1 |
| 3 | 출석 기록을 계정마다 저장하기 | 게임을 다시 켜도 받은 칸과 오늘 받았는지가 유지된다 | 2 |
| 4 | 다음 날 이어서 다음 칸 받기 | 다음 날(며칠 뒤)에는 다음 칸을 받고, 시계를 되돌리면 받을 수 없다 | 3 |
| 5 | 7일을 채우면 1일차부터 다시 받기 | 7일차를 받은 날은 체크 7개, 다음 날 체크가 지워지고 1일차를 받는다 | 4 |
| 6 | 게임에 들어오면 출석 창 자동으로 열기 | 받을 보상이 있으면 GameScene에 들어올 때 창이 열린다 | 2, 3 |

---

## 이슈 1. 출석 창을 열어 7일치 보상 보기

### 설명

HUD의 출석 버튼으로 출석 창을 열고 닫는다. 창의 7칸에 보상표의 일차·재화 아이콘·금액을 채운다. 아직 수령과 저장은 없고, 모든 칸은 "아직 먼 칸" 모습이다.

- 4.Domain: `AttendanceRewardSpec`, `AttendanceRewardTableSO`, `Attendance`(보상표를 검사하고 들고 있는 데까지), `IReadOnlyAttendance`
- 3.Manager: `AttendanceManager`(`--- Manager ---` 아래 배치, 보상표 연결, `Get()`으로 `IReadOnlyAttendance` 제공)
- 데이터: `Assets/07_Data/AttendanceRewardTable.asset`(10 젬, 20 젬, 1,000,000 골드, 50 젬, 100 젬, 500 젬, 1000 젬)
- UI: `UI_AttendanceButton`(누르면 팝업을 켬), `UI_AttendancePopup`(`CloseButton`으로 끔), `UI_AttendanceSlot` ×7(`Day`, `Amount`, `Coin`)

### 완료 조건

**EditMode 테스트**

- Given 7줄짜리 올바른 보상표, When `Attendance`를 만들면, Then 1~7일차의 보상을 표 순서대로 돌려준다.
- Given 7줄이 아닌 보상표(6줄 또는 8줄), When `Attendance`를 만들면, Then 예외가 난다.
- Given 금액이 0 이하인 줄이 있는 보상표, When `Attendance`를 만들면, Then 예외가 난다.
- Given 골드·젬이 아닌 재화(`Ruby`)가 있는 보상표, When `Attendance`를 만들면, Then 예외가 난다.

**Play로 확인**

- Given GameScene에 로그인해 들어온 상태, When HUD의 `AttendanceButton`을 누르면, Then 출석 창이 열린다.
- Given 출석 창이 열린 상태, When `CloseButton`을 누르면, Then 창이 닫히고 다시 버튼으로 열 수 있다.
- Given 출석 창이 열린 상태, When 7칸을 보면, Then `Day`에 `1일차`~`7일차`, `Amount`에 줄임 표기 금액(3일차는 1,000,000 골드의 줄임 표기)이 보이고, `Coin`은 골드 칸에서 골드 아이콘, 젬 칸에서 젬 아이콘(`UI_ic_gem.png`)이다.
- Given `AttendanceManager`에 보상표가 연결되지 않은 상태, When Play를 누르면, Then Console에 원인을 적은 예외가 난다.
- 세로 화면(1080×2400)에서 텍스트가 칸을 넘지 않는다.

---

## 이슈 2. 오늘의 출석 보상 받기

### 설명

오늘 받을 칸에서 「보상 수령」을 누르면 재화를 받고 그 칸에 체크가 찍힌다. 하루에 한 번만 받는다. 이 이슈에서는 상태를 메모리에만 들고 있다(게임을 다시 켜면 처음부터, 저장은 이슈 3).

- 4.Domain: `Attendance`에 `ClaimedCount`, `LastClaimDate`, `CanClaim(today)`, `GetSlotState(day, today)`, `TryClaim(today, out Currency reward)`, 칸 상태 enum(받은 칸 / 오늘 받을 칸 / 아직 먼 칸), `IClock`
- 5.Repository: `LocalClock`(`DateTime.Now.Date`)
- 3.Manager: `AttendanceManager`에 `CanClaim`, `TryClaim(out Currency reward)`, `OnAttendanceChanged(IReadOnlyAttendance)`
- 2.UseCase: `ClaimAttendanceUseCase`(`CanExecute` / `Execute`, 출석 기록 먼저 → `CurrencyManager.Add`)
- UI: `UI_AttendanceSlot` 상태 표시(`DoneCover`·`Check`·`CheckIcon` / `ReadyBg`·`Highlight`·`Sparkle`), `UI_AttendancePopup`의 `ClaimButton`·`MessageText`, 켜질 때와 `OnAttendanceChanged` 때 다시 그리기

### 완료 조건

**EditMode 테스트**

- Given 한 번도 받지 않은 출석, When 오늘 받을 수 있는지 물으면, Then 받을 수 있고 1일차가 "오늘 받을 칸", 나머지는 "아직 먼 칸"이다.
- Given 한 번도 받지 않은 출석, When 오늘 `TryClaim`하면, Then 성공하고 1일차 보상(10 젬)을 돌려주며, `ClaimedCount`는 1, `LastClaimDate`는 오늘이 되고 1일차는 "받은 칸"이다.
- Given 오늘 이미 받은 출석, When 같은 날 다시 `TryClaim`하면, Then 실패하고 보상을 돌려주지 않으며 상태가 바뀌지 않는다.
- Given 오늘 이미 받은 출석, When 받을 수 있는지 물으면, Then 받을 수 없고 "오늘 받을 칸"이 없다.

**Play로 확인**

- Given 오늘 아직 받지 않은 상태, When 출석 창을 열면, Then 1일차 칸에 `ReadyBg`·`Highlight`·`Sparkle`이 켜지고, `ClaimButton`이 눌리며, `MessageText`는 "오늘 출석 보상을 받으세요."이다.
- Given 1일차를 받을 수 있는 상태, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고, 창은 열린 채로 1일차 칸에 `DoneCover`·`Check`가 켜진다.
- Given 오늘 이미 받은 상태, When 창을 보면, Then `ClaimButton`은 `interactable = false`이고 `MessageText`는 "내일 다시 와 주세요."이다. 창을 닫았다 다시 열어도 같다.
- 매니저 코드에 `TMPro`·`UnityEngine.UI`·UI 클래스 참조가 없고, Console에 컴파일 오류가 없다.

---

## 이슈 3. 출석 기록을 계정마다 저장하기

### 설명

출석 상태를 로그인한 이메일마다 `PlayerPrefs`에 저장하고, 게임을 시작할 때 불러온다.

- 4.Domain: `IAttendanceRepository`
- 5.Repository: `PlayerPrefsAttendanceRepository`(`{email}_Attendance_ClaimedCount`, `{email}_Attendance_LastClaimDate` = `yyyy-MM-dd`, InvariantCulture)
- 3.Manager: `Awake`에서 이메일로 저장소를 만들고 불러오기(이메일이 없으면 LoginScene으로), `ClaimedCount`를 0~7로 보정, 수령 후 저장
- `Attendance`가 저장된 상태(`ClaimedCount`, `LastClaimDate`)로 만들어질 수 있게 한다.

### 완료 조건

**EditMode 테스트**

- Given `ClaimedCount` 3, `LastClaimDate` 어제인 상태로 만든 출석, When 오늘 칸 상태를 보면, Then 1~3일차는 "받은 칸", 4일차는 "오늘 받을 칸"이다.
- Given 0~7 범위를 벗어난 `ClaimedCount`(예: -1, 8), When `Attendance`를 만들면, Then 예외가 난다(범위 보정은 매니저가 먼저 한다).

**Play로 확인**

- Given 1일차를 받은 상태, When Play를 멈췄다가 다시 로그인해 들어오면, Then 1일차에 체크가 있고 `ClaimButton`은 꺼져 있다.
- Given 계정 A로 1일차를 받은 상태, When 계정 B로 로그인하면, Then B의 출석 창에서는 1일차를 받을 수 있다. 다시 A로 로그인하면 A의 기록이 그대로다.
- Given `LastClaimDate` 키에 해석할 수 없는 문자열을 넣은 상태, When 게임에 들어오면, Then 오류 없이 기록이 없는 상태(1일차부터)로 시작한다.
- Given `ClaimedCount` 키에 99를 넣은 상태, When 게임에 들어오면, Then 오류 없이 7로 보정되어 표시된다.
- Given 로그인 없이 GameScene을 바로 연 상태, When Play를 누르면, Then 경고를 남기고 LoginScene이 열린다.

---

## 이슈 4. 다음 날 이어서 다음 칸 받기

### 설명

누적 출석 규칙을 완성한다. 다음 날(또는 며칠 뒤)에는 다음 칸을 받고, 기기 시계가 마지막으로 받은 날짜보다 과거이면 받을 수 없다.

- 4.Domain: `Attendance`의 날짜 비교를 "오늘 > `LastClaimDate`일 때만 받을 수 있음"으로 마무리하고, 1~6일차 진행을 다룬다.
- Play 확인에서는 `LastClaimDate` 키를 과거·미래 날짜로 바꿔 다른 날을 흉내 낸다.

### 완료 조건

**EditMode 테스트**

- Given 어제 1일차를 받은 출석, When 오늘 `TryClaim`하면, Then 성공하고 2일차 보상(20 젬)을 돌려주며 `ClaimedCount`는 2이다.
- Given 3일 전에 3일차까지 받은 출석, When 오늘 `TryClaim`하면, Then 성공하고 4일차 보상(50 젬)을 돌려준다(빠진 날은 넘어가고 진행도는 그대로).
- Given 2일차까지 받은 출석, When 다음 날 3일차를 받으면, Then 1,000,000 골드를 돌려준다.
- Given `LastClaimDate`가 내일인 출석(기기 시계가 과거로 감), When 오늘 받을 수 있는지 묻거나 `TryClaim`하면, Then 받을 수 없고 상태가 바뀌지 않는다.

**Play로 확인**

- Given 1일차를 받은 뒤 `LastClaimDate` 키를 어제로 바꾼 상태, When 게임에 들어와 창을 열면, Then 1일차에 체크, 2일차가 "오늘 받을 칸"이고, 받으면 HUD 젬이 20 는다.
- Given 2일차까지 받고 `LastClaimDate`를 어제로 바꾼 상태, When 3일차를 받으면, Then HUD 골드가 1,000,000 는다.
- Given `LastClaimDate` 키를 내일로 바꾼 상태, When 창을 열면, Then `ClaimButton`이 꺼져 있고 "내일 다시 와 주세요."가 보인다.

---

## 이슈 5. 7일을 채우면 1일차부터 다시 받기

### 설명

7일차를 받은 날에는 체크 7개를 모두 보여 주고, 다음 날 체크를 모두 지운 채 1일차를 받게 한다. 바퀴 넘김은 저장하지 않고 엔티티가 계산한다.

- 4.Domain: `Attendance`에서 `ClaimedCount == 7`이고 오늘 > `LastClaimDate`이면 다음 칸을 1일차로 계산하고, 그 바퀴의 칸 상태는 모두 "받은 칸"이 아닌 것으로 본다. 수령하면 `ClaimedCount`는 1이 된다.

### 완료 조건

**EditMode 테스트**

- Given 어제 6일차까지 받은 출석, When 오늘 `TryClaim`하면, Then 7일차 보상(1000 젬)을 돌려주고 `ClaimedCount`는 7이며, 같은 날 칸 상태는 7칸 모두 "받은 칸"이다.
- Given 7일차까지 받은 날과 같은 날, When 받을 수 있는지 물으면, Then 받을 수 없다.
- Given 어제 7일차까지 받은 출석, When 오늘 칸 상태를 보면, Then 1일차가 "오늘 받을 칸", 2~7일차는 "아직 먼 칸"이다.
- Given 어제 7일차까지 받은 출석, When 오늘 `TryClaim`하면, Then 1일차 보상(10 젬)을 돌려주고 `ClaimedCount`는 1이다.

**Play로 확인**

- Given `ClaimedCount` 6, `LastClaimDate` 어제로 바꾼 상태, When 7일차를 받으면, Then HUD 젬이 1000 늘고 체크 7개가 모두 보이며 버튼이 꺼진다.
- Given 위 상태에서 `LastClaimDate`를 어제로 바꾼 뒤, When 게임에 다시 들어와 창을 열면, Then 체크가 모두 지워지고 1일차가 "오늘 받을 칸"이며, 받으면 HUD 젬이 10 는다.

---

## 이슈 6. 게임에 들어오면 출석 창 자동으로 열기

### 설명

로그인 후 GameScene에 들어왔을 때 받을 수 있는 상태이면 출석 창을 한 번 자동으로 연다. 팝업은 비활성이라 스스로 확인할 수 없으므로, 항상 켜져 있는 `UI_AttendanceButton`이 `Start`에서 확인한다.

- UI: `UI_AttendanceButton.Start`에서 `AttendanceManager.CanClaim`이 참이면 팝업을 켠다.

### 완료 조건

**EditMode 테스트**

- 없음 (받을 수 있는지의 판정은 이슈 2·4·5의 테스트로 확인했다).

**Play로 확인**

- Given 오늘 아직 받지 않은 계정, When 로그인해 GameScene에 들어오면, Then 출석 창이 자동으로 열려 있다.
- Given 오늘 이미 받은 계정, When 로그인해 GameScene에 들어오면, Then 출석 창이 열리지 않는다.
- Given 자동으로 열린 창, When 받지 않고 `CloseButton`으로 닫으면, Then 같은 플레이 중에는 다시 저절로 열리지 않고, HUD 버튼으로는 열 수 있다.
- Given 자동으로 열린 창에서 보상을 받은 계정, When 다시 로그인해 들어오면, Then 창이 열리지 않는다.
