# 이슈 2. 오늘의 출석 보상 받기

- 근거 문서: `issues.md`의 이슈 2, `prd.md`, `spec-fixed.md`
- 상태: 시나리오 승인
- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

## 시그니처

이슈 1에서 정한 `Attendance`(생성자, `DayCount`, `GetReward`)는 그대로 두고, 이 이슈에서 수령 상태와 규칙을 더한다. 상태는 메모리에만 들고 있다(저장은 이슈 3). 날짜 비교의 마무리(다음 날·며칠 뒤·시계 되돌리기)는 이슈 4, 7일차 이후 바퀴 넘김은 이슈 5이므로 이 이슈의 시나리오에 넣지 않는다.

| 파일 | 종류 | 새로 만듦·고침 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/SlotState.cs` | enum | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IClock.cs` | interface | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` | interface | 고침 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | class (엔티티) | 고침 |
| `Assets/01_Script/Outgame/Attendance/5.Repository/LocalClock.cs` | class | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | MonoBehaviour (`SingletonBehaviour`) | 고침 |
| `Assets/01_Script/Outgame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | class | 새로 만듦 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` | MonoBehaviour | 고침 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | MonoBehaviour | 고침 |

### `SlotState`

```csharp
// 출석 창 한 칸의 상태
public enum SlotState
{
    // 받은 칸 (UI: DoneCover, Check)
    Claimed,

    // 오늘 받을 칸 (UI: ReadyBg, Highlight, Sparkle)
    Ready,

    // 아직 먼 칸
    Locked
}
```

### `IClock`

```csharp
// 오늘 날짜를 알려 주는 약속. 테스트에서 날짜를 흉내 내거나 서버 시각으로 바꿀 수 있게 한다
public interface IClock
{
    // 오늘 날짜 (시각은 버린 날짜)
    DateTime Today { get; }
}
```

### `IReadOnlyAttendance` (고침)

```csharp
// 출석을 읽기만 하는 약속. UI는 이것으로 표시만 한다
public interface IReadOnlyAttendance
{
    // day일차(1~7)의 보상 (이슈 1에서 정함)
    Currency GetReward(int day);

    // 이번 바퀴에서 받은 칸 수 (0~7)
    int ClaimedCount { get; }

    // 마지막으로 보상을 받은 날짜. 한 번도 받지 않았으면 null
    DateTime? LastClaimDate { get; }

    // today에 보상을 받을 수 있는지
    bool CanClaim(DateTime today);

    // today 기준으로 day일차(1~7) 칸의 상태
    SlotState GetSlotState(int day, DateTime today);
}
```

### `Attendance` (고침)

```csharp
// 출석 보상표와 수령 상태를 들고 출석 규칙을 지키는 엔티티
public class Attendance : IReadOnlyAttendance
{
    // 한 바퀴의 칸 수 (이슈 1)
    public const int DayCount = 7;

    // 이번 바퀴에서 받은 칸 수. TryClaim으로만 바뀐다
    public int ClaimedCount { get; private set; }

    // 마지막으로 보상을 받은 날짜(시각 없음). 한 번도 받지 않았으면 null
    public DateTime? LastClaimDate { get; private set; }

    // 보상표를 검사하고 일차별 보상으로 바꿔 들고 있는다 (이슈 1, 바뀌지 않음)
    public Attendance(IReadOnlyList<AttendanceRewardSpec> rewardSpecs);

    // day일차(1~7)의 보상 (이슈 1, 바뀌지 않음)
    public Currency GetReward(int day);

    // today(날짜만 본다)에 보상을 받을 수 있는지
    public bool CanClaim(DateTime today);

    // today 기준 day일차(1~7) 칸의 상태: 받은 칸 / 오늘 받을 칸 / 아직 먼 칸
    public SlotState GetSlotState(int day, DateTime today);

    // 받을 수 있으면 다음 칸을 받아 ClaimedCount와 LastClaimDate를 바꾸고 그 칸의 보상을 reward로 돌려준다
    public bool TryClaim(DateTime today, out Currency reward);
}
```

### `LocalClock`

```csharp
// 기기 현지 시각으로 오늘 날짜를 알려 주는 IClock 구현체
public class LocalClock : IClock
{
    // DateTime.Now.Date
    public DateTime Today { get; }
}
```

### `AttendanceManager` (고침)

```csharp
// 보상표로 출석을 만들고, 수령을 기록하고, 바뀌면 알리는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 출석이 바뀌었음을 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 받을 수 있는지 (_clock.Today로 판정)
    public bool CanClaim { get; }

    // Awake에서 보상표로 Attendance를 만들 때 LocalClock도 만들어 둔다 (이슈 1에서 바뀜)
    protected override void Awake();

    // 오늘 기준 day일차 칸의 상태 (UI가 오늘 날짜를 몰라도 되도록)
    public SlotState GetSlotState(int day);

    // 받을 수 있으면 수령을 기록하고 OnAttendanceChanged로 알린다. 재화는 지급하지 않는다(유스케이스가 한다)
    public bool TryClaim(out Currency reward);
}
```

### `ClaimAttendanceUseCase`

```csharp
// 출석 기록과 재화 지급을 정해진 순서(기록 먼저, 지급 나중)로 묶은 유스케이스
public class ClaimAttendanceUseCase
{
    // 오늘 받을 수 있는지 (UI의 ClaimButton 상태)
    public bool CanExecute();

    // 다시 확인한 뒤 AttendanceManager.TryClaim → CurrencyManager.Add 순서로 실행하고 성공 여부를 돌려준다
    public bool Execute();
}
```

### `UI_AttendanceSlot` (고침)

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _checkIcon;
    [SerializeField] private GameObject _readyBg;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _sparkle;

    // "N일차", 줄임 표기 금액, 아이콘을 채운다 (이슈 1)
    public void Bind(int day, Currency reward, Sprite icon);

    // 칸 상태에 맞는 자식만 켜고 나머지는 끈다
    public void SetState(SlotState state);
}
```

### `UI_AttendancePopup` (고침)

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    // 창을 켠다 (이슈 1)
    public void Open();

    // 칸 수를 확인하고 닫기·수령 버튼을 연결한다
    private void Awake();

    // OnAttendanceChanged를 구독한다
    private void Start();

    // OnAttendanceChanged 구독을 해제한다
    private void OnDestroy();

    // 켜질 때마다 7칸과 버튼·메시지를 다시 그린다
    private void OnEnable();

    // 7칸의 보상과 상태, ClaimButton, MessageText를 다시 그린다
    private void Refresh();

    // ClaimButton을 눌렀을 때 ClaimAttendanceUseCase를 실행한다
    private void OnClaimButtonClicked();

    // 출석이 바뀌었을 때 다시 그린다
    private void OnAttendanceChanged(IReadOnlyAttendance attendance);

    // 창을 끈다 (이슈 1)
    private void Close();
}
```

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance.CanClaim` | 오늘 이미 받음 (같은 날, 시각이 달라도) | `false` |
| `Attendance.GetSlotState` | `day`가 1~7 밖 (0, 8) | `ArgumentOutOfRangeException` |
| `Attendance.TryClaim` | 오늘 이미 받음 | `false`, `reward`는 `default`(금액 0), `ClaimedCount`·`LastClaimDate` 그대로 |
| `AttendanceManager.TryClaim` | 오늘 이미 받음 | `false`, 이벤트 알리지 않음 |
| `ClaimAttendanceUseCase.Execute` | `CanExecute()`가 `false` | `false`, 재화는 지급하지 않음 |

### 정하면서 내린 판단

- `LastClaimDate`는 `DateTime?`이다. "한 번도 받지 않음"과 "어느 날 받음"을 구별하기 위해서다. 이슈 3의 "기록이 없으면 빈 문자열"과 맞는다.
- `Attendance`는 `today`의 시각을 버리고 날짜(`.Date`)로만 비교하고, `LastClaimDate`에도 날짜만 담는다(ADR-3).
- 이 이슈의 `CanClaim`은 "기록이 없거나 `today` > `LastClaimDate`"(ADR-3)이다. 다음 날·며칠 뒤·시계 되돌리기를 테스트로 확인하는 일은 이슈 4, `ClaimedCount`가 7일 때의 바퀴 넘김은 이슈 5로 미룬다.
- `GetSlotState`는 `ClaimedCount` 이하의 일차를 `Claimed`, 받을 수 있는 날에 한해 `ClaimedCount + 1`일차를 `Ready`, 나머지를 `Locked`로 본다.
- `Attendance` 생성자는 이슈 1 그대로다(저장된 상태로 만들기는 이슈 3). 그래서 이 이슈의 테스트에서 "오늘 이미 받은 출석"은 `TryClaim`을 한 번 한 출석으로 만든다.
- 매니저의 `CanClaim`은 `issues.md`·ADR-8의 쓰임(`AttendanceManager.CanClaim`이 참이면)에 따라 프로퍼티로 둔다.
- UI가 오늘 날짜를 몰라도 되도록 매니저에 `GetSlotState(int day)`를 더한다(`_clock.Today`를 넘김). 이 멤버와 `UI_AttendanceSlot.SetState`는 문서에 없던 멤버 이름이다(클래스·파일은 모두 `spec-fixed.md`의 파일 구성에 있다).
- 저장(`Save`)과 이메일 확인은 이슈 3에서 더한다. 이 이슈의 `AttendanceManager.TryClaim`은 메모리 상태만 바꾼다.

## 테스트 시나리오

대상은 `Attendance`(4.Domain)뿐이다. `IClock`·`LocalClock`·매니저·유스케이스·UI는 「Play로 확인」에서 본다. "오늘"은 테스트가 정한 한 날짜이고, "오늘 이미 받은 출석"은 그날 `TryClaim`을 한 번 한 출석이다. 이미 있는 코드가 만족하는 시나리오는 없다(`CanClaim`·`GetSlotState`·`TryClaim`·`ClaimedCount`·`LastClaimDate`가 모두 새 멤버다).

### 정상
- [x] [정상] `Attendance.CanClaim` — 한 번도 받지 않은 출석이면 오늘 받을 수 있다(`true`)
- [x] [정상] `Attendance.GetSlotState` — 한 번도 받지 않은 출석이면 1일차는 `Ready`(오늘 받을 칸)이다
- [x] [정상] `Attendance.GetSlotState` — 한 번도 받지 않은 출석이면 2~7일차는 모두 `Locked`(아직 먼 칸)이다
- [x] [정상] `Attendance.TryClaim` — 한 번도 받지 않은 출석에서 오늘 `TryClaim`하면 `true`를 돌려준다
- [x] [정상] `Attendance.TryClaim` — 한 번도 받지 않은 출석에서 오늘 `TryClaim`하면 `reward`는 1일차 보상 10 젬(`CurrencyType.Gem`, 10)이다
- [x] [정상] `Attendance.ClaimedCount` — 한 번도 받지 않은 출석에서 오늘 `TryClaim`하면 1이 된다
- [x] [정상] `Attendance.LastClaimDate` — 한 번도 받지 않은 출석에서 오늘 `TryClaim`하면 오늘 날짜가 된다
- [x] [정상] `Attendance.GetSlotState` — 오늘 `TryClaim`한 뒤에는 1일차가 `Claimed`(받은 칸)이다

### 경계
- [x] [경계] `Attendance.ClaimedCount` — 한 번도 받지 않은 출석은 0이다
- [x] [경계] `Attendance.LastClaimDate` — 한 번도 받지 않은 출석은 `null`이다
- [x] [경계] `Attendance.GetSlotState` — 0일차를 물으면 `ArgumentOutOfRangeException`이 난다
- [x] [경계] `Attendance.GetSlotState` — 8일차를 물으면 `ArgumentOutOfRangeException`이 난다
- [x] [경계] `Attendance.TryClaim` — 오늘 낮 12시에 받은 뒤 같은 날 밤 11시 59분으로 다시 `TryClaim`하면 `false`이다(시각이 아니라 날짜로 비교)
- [x] [경계] `Attendance.LastClaimDate` — 오늘 낮 12시를 `today`로 `TryClaim`하면 시각 없이 그날 자정(날짜만)이 된다
- [x] [경계] `Attendance.GetSlotState` — 오늘 `TryClaim`한 뒤에는 2~7일차가 모두 `Locked`이다

### 예외
- [x] [예외] `Attendance.TryClaim` — 오늘 이미 받은 출석에서 같은 날 다시 `TryClaim`하면 `false`를 돌려준다
- [x] [예외] `Attendance.TryClaim` — 오늘 이미 받은 출석에서 같은 날 다시 `TryClaim`하면 `reward`는 금액 0(`IsZero`)이다
- [x] [예외] `Attendance.TryClaim` — 오늘 이미 받은 출석에서 같은 날 다시 `TryClaim`해도 `ClaimedCount`는 1 그대로이다
- [x] [예외] `Attendance.TryClaim` — 오늘 이미 받은 출석에서 같은 날 다시 `TryClaim`해도 `LastClaimDate`는 오늘 그대로이다
- [x] [예외] `Attendance.CanClaim` — 오늘 이미 받은 출석에서 같은 날 물으면 받을 수 없다(`false`)
- [x] [예외] `Attendance.GetSlotState` — 오늘 이미 받은 출석에서 같은 날 1~7일차를 모두 물어도 `Ready`(오늘 받을 칸)인 칸이 없다

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 한 번도 받지 않은 출석, When 오늘 받을 수 있는지 물으면, Then 받을 수 있고 1일차가 "오늘 받을 칸", 나머지는 "아직 먼 칸"이다. | [정상] `CanClaim` — 한 번도 받지 않음 / [정상] `GetSlotState` — 1일차 `Ready` / [정상] `GetSlotState` — 2~7일차 `Locked` |
| Given 한 번도 받지 않은 출석, When 오늘 `TryClaim`하면, Then 성공하고 1일차 보상(10 젬)을 돌려주며, `ClaimedCount`는 1, `LastClaimDate`는 오늘이 되고 1일차는 "받은 칸"이다. | [정상] `TryClaim` — `true` / [정상] `TryClaim` — 10 젬 / [정상] `ClaimedCount` 1 / [정상] `LastClaimDate` 오늘 / [정상] `GetSlotState` — 수령 뒤 1일차 `Claimed` |
| Given 오늘 이미 받은 출석, When 같은 날 다시 `TryClaim`하면, Then 실패하고 보상을 돌려주지 않으며 상태가 바뀌지 않는다. | [예외] `TryClaim` — `false` / [예외] `TryClaim` — `reward` 금액 0 / [예외] `TryClaim` — `ClaimedCount` 그대로 / [예외] `TryClaim` — `LastClaimDate` 그대로 / [경계] `TryClaim` — 같은 날 다른 시각 |
| Given 오늘 이미 받은 출석, When 받을 수 있는지 물으면, Then 받을 수 없고 "오늘 받을 칸"이 없다. | [예외] `CanClaim` — `false` / [예외] `GetSlotState` — `Ready`인 칸 없음 |
| (시그니처에서 추가) | [경계] `ClaimedCount` 0 / [경계] `LastClaimDate` `null` / [경계] `GetSlotState` — 0일차 / [경계] `GetSlotState` — 8일차 / [경계] `LastClaimDate` — 시각 버림 / [경계] `GetSlotState` — 수령 뒤 2~7일차 `Locked` |

## Play로 확인

- [ ] Given 오늘 아직 받지 않은 상태, When 출석 창을 열면, Then 1일차 칸에 `ReadyBg`·`Highlight`·`Sparkle`이 켜지고, `ClaimButton`이 눌리며, `MessageText`는 "오늘 출석 보상을 받으세요."이다.
- [ ] Given 1일차를 받을 수 있는 상태, When `ClaimButton`을 누르면, Then HUD의 젬이 10 늘고, 창은 열린 채로 1일차 칸에 `DoneCover`·`Check`가 켜진다.
- [ ] Given 오늘 이미 받은 상태, When 창을 보면, Then `ClaimButton`은 `interactable = false`이고 `MessageText`는 "내일 다시 와 주세요."이다. 창을 닫았다 다시 열어도 같다.
- [ ] 매니저 코드에 `TMPro`·`UnityEngine.UI`·UI 클래스 참조가 없고, Console에 컴파일 오류가 없다.
