# 이슈 3. 출석 기록을 계정마다 저장하기

- 근거 문서: `issues.md`의 이슈 3, `prd.md`, `spec-fixed.md`
- 상태: Green 완료
- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

## 시그니처

이슈 1·2에서 정한 `Attendance`의 기존 멤버(생성자 `Attendance(rewardSpecs)`, `DayCount`, `ClaimedCount`, `LastClaimDate`, `GetReward`, `CanClaim`, `GetSlotState`, `TryClaim`)와 `IReadOnlyAttendance`는 바뀌지 않는다. 기존 생성자는 "한 번도 받지 않은 출석"으로 그대로 두고, 저장된 상태로 만드는 생성자를 하나 더한다. 다음 날 이어받기(이슈 4)와 바퀴 넘김(이슈 5)은 이 이슈의 시나리오에 넣지 않는다.

| 파일 | 종류 | 새로 만듦·고침 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IAttendanceRepository.cs` | interface | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | class (엔티티) | 고침 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` | class | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | MonoBehaviour (`SingletonBehaviour`) | 고침 |

### `IAttendanceRepository`

```csharp
// 출석 상태(받은 칸 수, 마지막으로 받은 날짜)를 저장하고 불러오는 약속. 저장 방식은 구현체가 정한다
public interface IAttendanceRepository
{
    // 출석의 ClaimedCount와 LastClaimDate를 저장한다
    void Save(IReadOnlyAttendance attendance);

    // 저장된 받은 칸 수를 읽는다 (없으면 0). 0~7 범위 보정은 호출하는 쪽이 한다
    int LoadClaimedCount();

    // 저장된 마지막으로 받은 날짜를 읽는다. 기록이 없거나 해석할 수 없으면 null
    DateTime? LoadLastClaimDate();
}
```

### `Attendance` (고침)

```csharp
public class Attendance : IReadOnlyAttendance
{
    // 보상표를 검사하고, 저장된 받은 칸 수와 마지막으로 받은 날짜로 상태를 되살린다 (lastClaimDate의 시각은 버린다)
    public Attendance(IReadOnlyList<AttendanceRewardSpec> rewardSpecs, int claimedCount, DateTime? lastClaimDate);
}
```

기존 `Attendance(IReadOnlyList<AttendanceRewardSpec> rewardSpecs)`는 `ClaimedCount` 0, `LastClaimDate` null로 만든다(바뀌지 않음).

### `PlayerPrefsAttendanceRepository`

```csharp
// 출석 상태를 PlayerPrefs에 저장하고 불러오는 저장소. 키 앞에 이메일을 붙여 계정마다 따로 저장한다
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 키 앞에 붙일 로그인한 계정의 이메일
    public PlayerPrefsAttendanceRepository(string email);

    // {email}_Attendance_ClaimedCount에 받은 칸 수를, {email}_Attendance_LastClaimDate에 yyyy-MM-dd(InvariantCulture)를 저장한다. 날짜가 null이면 빈 문자열
    public void Save(IReadOnlyAttendance attendance);

    // 저장된 받은 칸 수를 읽는다 (없으면 0)
    public int LoadClaimedCount();

    // 저장된 날짜를 읽는다. 빈 문자열이거나 yyyy-MM-dd로 해석할 수 없으면 null
    public DateTime? LoadLastClaimDate();
}
```

### `AttendanceManager` (고침)

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 보상표 연결을 확인하고, 로그인한 이메일로 저장소를 만들어 저장된 상태를 불러와 Attendance를 만든다 (이슈 2에서 바뀜)
    protected override void Awake();

    // 받을 수 있으면 수령을 기록하고 저장한 뒤 OnAttendanceChanged로 알린다 (이슈 2에서 바뀜: 저장을 더함)
    public bool TryClaim(out Currency reward);
}
```

`Awake`의 순서: ① 보상표가 없으면 예외(이슈 1) → ② 이메일이 없으면 경고를 남기고 LoginScene을 열고 멈춤(`UpgradeManager`와 같은 방식) → ③ `PlayerPrefsAttendanceRepository(email)` 만들기 → ④ 저장된 값 불러오기 → ⑤ 날짜가 없으면 받은 칸 수는 0으로, 있으면 받은 칸 수를 0~7로 보정 → ⑥ `new Attendance(_rewardTable.Specs, claimedCount, lastClaimDate)` → ⑦ `LocalClock` 만들기.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance` 생성자(저장된 상태) | `rewardSpecs`가 null | `ArgumentNullException` |
| `Attendance` 생성자(저장된 상태) | 보상표가 잘못됨 (줄 수·금액·재화) | 이슈 1의 예외가 그대로 나감 (`ArgumentException`) |
| `Attendance` 생성자(저장된 상태) | `claimedCount`가 0~7 밖 (-1, 8, 99) | `ArgumentOutOfRangeException`. 메시지에 실제 값 |
| `Attendance` 생성자(저장된 상태) | `claimedCount`가 1 이상인데 `lastClaimDate`가 null | `ArgumentException`. 메시지에 받은 칸 수 |
| `PlayerPrefsAttendanceRepository` 생성자 | 이메일이 null 또는 빈 문자열 | `ArgumentException` |
| `PlayerPrefsAttendanceRepository.LoadLastClaimDate` | 값이 비었거나 해석할 수 없음 | 예외 없이 `null` |
| `AttendanceManager.Awake` | 로그인한 이메일이 없음 | 경고를 남기고 LoginScene을 연다 (예외 아님) |

### 정하면서 내린 판단

- `Attendance` 생성자는 오버로드로 하나 더한다. 기존 생성자를 지우면 이슈 1·2의 테스트와 "기록이 없는 출석"의 쓰임이 모두 깨지기 때문이다.
- 범위 보정은 매니저, 범위 검사는 엔티티가 한다. 엔티티는 0~7 밖의 값을 보정하지 않고 `ArgumentOutOfRangeException`으로 알린다(완료 조건).
- 받은 칸 수가 1 이상인데 날짜가 없는 상태("받은 적이 있다는데 언제인지 모름")는 있을 수 없는 상태다. 이 상태로는 `CanClaim`이 항상 참이 되어 7칸에서 `TryClaim`이 배열 밖을 읽게 되므로 엔티티가 막는다. 이 규칙은 완료 조건에는 없고 시그니처에서 추가했다. 받은 칸 수 0에 날짜가 있는 상태는 막지 않는다(`TryClaim`이 1일차를 주므로 안전하다).
- 매니저는 날짜가 해석되지 않으면(저장소가 `null`) 받은 칸 수도 0으로 둔다. 완료 조건의 "기록이 없는 상태(1일차부터)"를 이렇게 읽었다.
- `IAttendanceRepository.Save`는 `Upgrade`가 아니라 `IReadOnlyAttendance`를 받는다. 저장소는 읽기만 하면 되기 때문이다.
- `Save`가 날짜를 `yyyy-MM-dd`, `CultureInfo.InvariantCulture`로 적고, 읽을 때도 같은 형식으로만 해석한다(`DateTime.TryParseExact`). 기기 언어 설정과 상관없다.
- 이 이슈에서 `ClaimedCount`가 7이고 오늘 > `LastClaimDate`인 상태로 들어오면 `TryClaim`이 아직 바퀴 넘김을 모른다. 그 규칙은 이슈 5의 몫이라 여기서는 다루지 않는다.
- 이메일이 없어 LoginScene으로 넘어가는 경우 `_attendance`는 만들어지지 않는다. `UpgradeManager`와 같은 방식이다.

## 테스트 시나리오

대상은 `Attendance`(4.Domain)뿐이다. `PlayerPrefsAttendanceRepository`·`AttendanceManager`는 `PlayerPrefs`와 씬을 쓰므로 「Play로 확인」에서 본다. "오늘"은 테스트가 정한 한 날짜이고 "어제"는 그 전날이다. 새 생성자 `Attendance(rewardSpecs, claimedCount, lastClaimDate)`가 모든 시나리오에 쓰이는 새 멤버라서, 이미 동작하는 시나리오는 없다.

### 정상
- [x] [정상] `Attendance` 생성자(저장된 상태) — `ClaimedCount` 3, `LastClaimDate` 어제로 만들면 `ClaimedCount`는 3이다
- [x] [정상] `Attendance` 생성자(저장된 상태) — `ClaimedCount` 3, `LastClaimDate` 어제로 만들면 `LastClaimDate`는 어제이다
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 3, `LastClaimDate` 어제인 출석에서 오늘 1~3일차를 물으면 모두 `Claimed`(받은 칸)이다
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 3, `LastClaimDate` 어제인 출석에서 오늘 4일차를 물으면 `Ready`(오늘 받을 칸)이다
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 3, `LastClaimDate` 어제인 출석에서 오늘 5~7일차를 물으면 모두 `Locked`(아직 먼 칸)이다
- [x] [정상] `Attendance.CanClaim` — `ClaimedCount` 3, `LastClaimDate` 어제인 출석에서 오늘 물으면 받을 수 있다(`true`)
- [x] [정상] `Attendance.CanClaim` — `ClaimedCount` 1, `LastClaimDate` 오늘인 출석(오늘 받고 다시 켠 상태)에서 오늘 물으면 받을 수 없다(`false`)
- [x] [정상] `Attendance.GetSlotState` — `ClaimedCount` 1, `LastClaimDate` 오늘인 출석에서 오늘 1일차를 물으면 `Claimed`이다

### 경계
- [x] [경계] `Attendance` 생성자(저장된 상태) — `ClaimedCount` 0, `LastClaimDate` null로 만들면 `ClaimedCount`는 0이다
- [x] [경계] `Attendance` 생성자(저장된 상태) — `ClaimedCount` 0, `LastClaimDate` null로 만들면 `LastClaimDate`는 `null`이다
- [x] [경계] `Attendance.GetSlotState` — `ClaimedCount` 0, `LastClaimDate` null로 만든 출석에서 오늘 1일차를 물으면 `Ready`이다
- [x] [경계] `Attendance` 생성자(저장된 상태) — `ClaimedCount` 7(최댓값), `LastClaimDate` 오늘이면 예외 없이 만들어지고 `ClaimedCount`는 7이다
- [x] [경계] `Attendance` 생성자(저장된 상태) — `ClaimedCount`가 -1(최솟값 바로 밖)이면 `ArgumentOutOfRangeException`이 난다
- [x] [경계] `Attendance` 생성자(저장된 상태) — `ClaimedCount`가 8(최댓값 바로 밖)이면 `ArgumentOutOfRangeException`이 난다
- [x] [경계] `Attendance` 생성자(저장된 상태) — `LastClaimDate`에 어제 낮 12시를 넘기면 `LastClaimDate`는 시각 없이 어제 자정이 된다

### 예외
- [x] [예외] `Attendance` 생성자(저장된 상태) — `ClaimedCount`가 99이면 `ArgumentOutOfRangeException`이 난다
- [x] [예외] `Attendance` 생성자(저장된 상태) — `ClaimedCount` 3, `LastClaimDate` null이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자(저장된 상태) — 보상표가 null이면 `ArgumentNullException`이 난다
- [x] [예외] `Attendance` 생성자(저장된 상태) — 보상표가 6줄이면 `ArgumentException`이 난다
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate` 오늘인 출석에서 오늘 `TryClaim`하면 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — `ClaimedCount` 1, `LastClaimDate` 오늘인 출석에서 오늘 `TryClaim`해도 `ClaimedCount`는 1 그대로이다

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given `ClaimedCount` 3, `LastClaimDate` 어제인 상태로 만든 출석, When 오늘 칸 상태를 보면, Then 1~3일차는 "받은 칸", 4일차는 "오늘 받을 칸"이다. | [정상] 생성자 — `ClaimedCount` 3 / [정상] 생성자 — `LastClaimDate` 어제 / [정상] `GetSlotState` — 1~3일차 `Claimed` / [정상] `GetSlotState` — 4일차 `Ready` |
| Given 0~7 범위를 벗어난 `ClaimedCount`(예: -1, 8), When `Attendance`를 만들면, Then 예외가 난다(범위 보정은 매니저가 먼저 한다). | [경계] 생성자 — -1 / [경계] 생성자 — 8 / [예외] 생성자 — 99 |
| (시그니처에서 추가) | [정상] `GetSlotState` — 5~7일차 `Locked` / [정상] `CanClaim` — 어제 받은 출석 `true` / [정상] `CanClaim` — 오늘 받은 출석 `false` / [정상] `GetSlotState` — 오늘 받은 출석 1일차 `Claimed` / [경계] 생성자 — 0, null (`ClaimedCount` 0, `LastClaimDate` null, 1일차 `Ready`) / [경계] 생성자 — 7 / [경계] 생성자 — 시각 버림 / [예외] 생성자 — 3, null / [예외] 생성자 — 보상표 null / [예외] 생성자 — 보상표 6줄 / [예외] `TryClaim` — 오늘 받은 출석 `false` / [예외] `TryClaim` — `ClaimedCount` 그대로 |

## Play로 확인

- [x] Given 1일차를 받은 상태, When Play를 멈췄다가 다시 로그인해 들어오면, Then 1일차에 체크가 있고 `ClaimButton`은 꺼져 있다.
- [x] Given 계정 A로 1일차를 받은 상태, When 계정 B로 로그인하면, Then B의 출석 창에서는 1일차를 받을 수 있다. 다시 A로 로그인하면 A의 기록이 그대로다.
- [x] Given `LastClaimDate` 키에 해석할 수 없는 문자열을 넣은 상태, When 게임에 들어오면, Then 오류 없이 기록이 없는 상태(1일차부터)로 시작한다.
- [x] Given `ClaimedCount` 키에 99를 넣은 상태, When 게임에 들어오면, Then 오류 없이 7로 보정되어 표시된다.
- [x] Given 로그인 없이 GameScene을 바로 연 상태, When Play를 누르면, Then 경고를 남기고 LoginScene이 열린다.

## 자율 루프 STOP

- 날짜: 2026-12-08
- 단계: 검증
- 이유: 완료 조건 미충족 1 — Play 「Given ClaimedCount 키에 99를 넣은 상태, When 게임에 들어오면, Then 오류 없이 7로 보정되어 표시된다.」가 partial. 보정된 7과 오늘보다 이전인 LastClaimDate가 함께 있으면 CanClaim(Attendance.cs:97-107)은 참인데 TryClaim의 `_rewards[ClaimedCount]`(Attendance.cs:142)가 `_rewards[7]`을 읽어 IndexOutOfRangeException이 난다. 바퀴 넘김은 이슈 5로 넘겼지만, 이번 이슈의 보정과 저장·불러오기로 이 상태에 곧바로 들어올 수 있다. 오늘 날짜인 경우는 정상(Play에서 7칸 체크·버튼 꺼짐 확인).
- 마친 단계: 시나리오 OK, Red OK(새 테스트 21), Green OK(1번째, 전체 90 통과), 화면 연결 OK(1번째, stub 6 구현), Play OK(1번째, pass 5/5, Console 오류 0), 검증 STOP
- 커밋하지 않은 변경: Attendance.cs, AttendanceTests.cs, IAttendanceRepository.cs, PlayerPrefsAttendanceRepository.cs, AttendanceManager.cs (각 .meta 포함), issue-3.md
- 사람이 볼 것: ClaimedCount 7이고 날짜가 과거일 때의 TryClaim 처리를 이슈 3에서 막을지(false 반환) 이슈 5(바퀴 넘김)로 미루고 그대로 둘지 정할 것. 이슈 5를 먼저 하면 자연히 풀린다.

### STOP 해소 (2026-12-08)

- 사용자가 "이슈 4~6 멈추지 말고 끝까지"라고 지시했다. 어느 쪽인지는 따로 답하지 않아 이슈 5로 미루는 쪽(2번)을 택했다. 이슈 3에서는 `TryClaim`을 막지 않고, 이 partial을 알고 커밋한다.
- 이슈 5(바퀴 넘김)에서 `ClaimedCount` 7이고 오늘 > `LastClaimDate`인 `TryClaim`이 `_rewards[7]`을 읽지 않고 1일차로 넘어가는지 반드시 확인한다.
