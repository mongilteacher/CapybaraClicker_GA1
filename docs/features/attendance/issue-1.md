# 이슈 1. 출석 창을 열어 7일치 보상 보기

- 근거 문서: `issues.md`의 이슈 1, `prd.md`, `spec-fixed.md`
- 상태: 시나리오 승인
- 테스트 파일: `Assets/01_Script/Tests/Editor/Attendance/AttendanceTests.cs`

## 시그니처

| 파일 | 종류 | 새로 만듦·고침 |
| --- | --- | --- |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardSpec.cs` | `[Serializable]` class | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/AttendanceRewardTableSO.cs` | ScriptableObject | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/IReadOnlyAttendance.cs` | interface | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/4.Domain/Attendance.cs` | class (엔티티) | 새로 만듦 |
| `Assets/01_Script/Outgame/Attendance/3.Manager/AttendanceManager.cs` | MonoBehaviour (`SingletonBehaviour`) | 새로 만듦 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` | MonoBehaviour | 새로 만듦 |
| `Assets/01_Script/UI/Attendance/UI_AttendancePopup.cs` | MonoBehaviour | 새로 만듦 |
| `Assets/01_Script/UI/Attendance/UI_AttendanceSlot.cs` | MonoBehaviour | 새로 만듦 |

### `AttendanceRewardSpec`

```csharp
// 출석 보상 한 줄의 기획 값 (Inspector에서 넣고 코드에서는 읽기만 한다)
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    // 보상 재화 종류
    public CurrencyType CurrencyType { get; }

    // 보상 금액
    public double Amount { get; }
}
```

### `AttendanceRewardTableSO`

```csharp
// 출석 보상 기획 값(AttendanceRewardSpec) 7줄을 담는 테이블 에셋
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _specs;

    // 1일차부터 7일차까지의 보상 기획 값. 코드에서는 읽기만 한다
    public IReadOnlyList<AttendanceRewardSpec> Specs { get; }
}
```

### `IReadOnlyAttendance`

```csharp
// 출석을 읽기만 하는 약속. UI는 이것으로 표시만 한다
public interface IReadOnlyAttendance
{
    // day일차(1~7)의 보상
    Currency GetReward(int day);
}
```

### `Attendance`

```csharp
// 출석 보상표를 검사해 들고 있는 출석 엔티티 (수령 상태는 이슈 2에서 더한다)
public class Attendance : IReadOnlyAttendance
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    // 보상표를 검사하고 일차별 보상(Currency)으로 바꿔 들고 있는다
    public Attendance(IReadOnlyList<AttendanceRewardSpec> rewardSpecs);

    // day일차(1~7)의 보상
    public Currency GetReward(int day);
}
```

### `AttendanceManager`

```csharp
// 보상표로 출석 엔티티를 만들고 읽기 전용으로 내주는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 보상표가 연결됐는지 확인하고 Attendance를 만든다
    protected override void Awake();

    // 출석을 읽기 전용으로 돌려준다
    public IReadOnlyAttendance Get();
}
```

### `UI_AttendanceButton`

```csharp
// HUD의 AttendanceButton에 붙어, 누르면 출석 창을 연다 (자동 열기는 이슈 6)
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    // 버튼 클릭을 연결한다
    private void Start();

    // 출석 창을 연다
    private void OnButtonClicked();
}
```

### `UI_AttendancePopup`

```csharp
// 7칸에 보상을 채워 보여 주고, CloseButton으로 닫히는 출석 창
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    // 창을 켠다 (꺼져 있어도 밖에서 부를 수 있다)
    public void Open();

    // 칸 수를 확인하고 닫기 버튼을 연결한다
    private void Awake();

    // 켜질 때마다 7칸을 다시 채운다
    private void OnEnable();

    // 창을 끈다
    private void Close();
}
```

### `UI_AttendanceSlot`

```csharp
// 출석 창의 한 칸. 일차·금액·재화 아이콘을 표시한다
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;

    // "N일차", 줄임 표기 금액, 아이콘을 채운다
    public void Bind(int day, Currency reward, Sprite icon);
}
```

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `Attendance` 생성자 | `rewardSpecs`가 null | `ArgumentNullException` |
| `Attendance` 생성자 | 줄 수가 7이 아님 (6줄, 8줄, 0줄) | `ArgumentException`. 메시지에 실제 줄 수 |
| `Attendance` 생성자 | 어떤 줄이 null | `ArgumentException`. 메시지에 일차 |
| `Attendance` 생성자 | 금액이 0 이하, NaN, 무한대 | `ArgumentException`. 메시지에 일차와 금액 |
| `Attendance` 생성자 | 재화가 Gold·Gem이 아님 (`Ruby`, `Count`, 정의되지 않은 값) | `ArgumentException`. 메시지에 일차와 종류 |
| `Attendance.GetReward` | `day`가 1~7 밖 (0, 8) | `ArgumentOutOfRangeException` |
| `AttendanceManager.Awake` | `_rewardTable`이 연결되지 않음 | `InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.")` |
| `AttendanceManager.Awake` | 보상표가 잘못됨 | `Attendance` 생성자의 예외가 그대로 나감 |
| `UI_AttendancePopup.Awake` | `_slots`가 7개가 아님 | `InvalidOperationException`. 메시지에 실제 개수 |

### 정하면서 내린 판단

- 보상표 검사는 `spec-fixed.md`의 "매니저 `Awake`"가 아니라 `issues.md`대로 `Attendance` 생성자에서 한다. 매니저는 테이블이 연결됐는지만 확인한다.
- `Attendance` 생성자는 SO가 아니라 `IReadOnlyList<AttendanceRewardSpec>`을 받는다. 테스트에서 SO 에셋 없이 `JsonUtility`로 Spec을 만들 수 있다(`UpgradeTests`와 같은 방식).
- 아이콘 두 개(`UI_ic_gold.png`, `UI_ic_gem.png`)는 팝업이 들고 있다가 칸에 넘긴다.
- 로그인 이메일 확인과 저장소는 이슈 3, 수령 상태와 `OnAttendanceChanged`는 이슈 2에서 더한다.

## 테스트 시나리오

대상은 `Attendance`(4.Domain)뿐이다. 매니저·UI는 「Play로 확인」에서 본다. 확정 보상표는 10 젬, 20 젬, 1,000,000 골드, 50 젬, 100 젬, 500 젬, 1000 젬이다.

### 정상
- [x] [정상] `Attendance` 생성자 — 골드·젬으로 된 확정 보상표 7줄이면 예외 없이 만들어진다
- [x] [정상] `Attendance.GetReward` — 확정 보상표로 1~7일차를 차례로 물으면 10 젬, 20 젬, 1,000,000 골드, 50 젬, 100 젬, 500 젬, 1000 젬을 표 순서대로 돌려준다

### 경계
- [x] [경계] `Attendance.GetReward` — 첫 칸인 1일차를 물으면 10 젬(`CurrencyType.Gem`, 10)을 돌려준다
- [x] [경계] `Attendance.GetReward` — 마지막 칸인 7일차를 물으면 1000 젬(`CurrencyType.Gem`, 1000)을 돌려준다
- [x] [경계] `Attendance.GetReward` — 0일차를 물으면 `ArgumentOutOfRangeException`이 난다
- [x] [경계] `Attendance.GetReward` — 8일차를 물으면 `ArgumentOutOfRangeException`이 난다
- [x] [경계] `Attendance` 생성자 — 보상표가 6줄이면 `ArgumentException`이 난다
- [x] [경계] `Attendance` 생성자 — 보상표가 8줄이면 `ArgumentException`이 난다
- [x] [경계] `Attendance` 생성자 — 어떤 줄의 금액이 0이면 `ArgumentException`이 난다
- [x] [경계] `Attendance` 생성자 — 보상표가 6줄이면 예외 메시지에 실제 줄 수 `6줄`이 들어 있다

### 예외
- [x] [예외] `Attendance` 생성자 — 보상표가 null이면 `ArgumentNullException`이 난다
- [x] [예외] `Attendance` 생성자 — 보상표가 0줄이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄이 null이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄의 금액이 음수(-10)이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄의 금액이 NaN이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄의 금액이 양의 무한대이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄의 재화가 `CurrencyType.Ruby`이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄의 재화가 `CurrencyType.Count`이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄의 금액이 음의 무한대이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄의 재화가 정의되지 않은 값 `(CurrencyType)99`이면 `ArgumentException`이 난다
- [x] [예외] `Attendance` 생성자 — 어떤 줄의 재화가 정의되지 않은 값 `(CurrencyType)(-1)`이면 `ArgumentException`이 난다

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| Given 7줄짜리 올바른 보상표, When `Attendance`를 만들면, Then 1~7일차의 보상을 표 순서대로 돌려준다. | [정상] 생성자 — 확정 보상표 7줄 / [정상] `GetReward` — 표 순서대로 / [경계] `GetReward` — 1일차 / [경계] `GetReward` — 7일차 |
| Given 7줄이 아닌 보상표(6줄 또는 8줄), When `Attendance`를 만들면, Then 예외가 난다. | [경계] 생성자 — 6줄 / [경계] 생성자 — 8줄 |
| Given 금액이 0 이하인 줄이 있는 보상표, When `Attendance`를 만들면, Then 예외가 난다. | [경계] 생성자 — 금액 0 / [예외] 생성자 — 금액 음수 |
| Given 골드·젬이 아닌 재화(`Ruby`)가 있는 보상표, When `Attendance`를 만들면, Then 예외가 난다. | [예외] 생성자 — `Ruby` |
| (시그니처에서 추가) | [경계] `GetReward` — 0일차 / [경계] `GetReward` — 8일차 / [예외] 생성자 — null / [예외] 생성자 — 0줄 / [예외] 생성자 — 줄이 null / [예외] 생성자 — NaN / [예외] 생성자 — 무한대 / [예외] 생성자 — `Count` |
| (ac-verifier 제안으로 추가) | [경계] 생성자 — 6줄 메시지에 `6줄` / [예외] 생성자 — 음의 무한대 / [예외] 생성자 — `(CurrencyType)99` / [예외] 생성자 — `(CurrencyType)(-1)` |

## Play로 확인

- [x] Given GameScene에 로그인해 들어온 상태, When HUD의 `AttendanceButton`을 누르면, Then 출석 창이 열린다.
- [x] Given 출석 창이 열린 상태, When `CloseButton`을 누르면, Then 창이 닫히고 다시 버튼으로 열 수 있다.
- [x] Given 출석 창이 열린 상태, When 7칸을 보면, Then `Day`에 `1일차`~`7일차`, `Amount`에 줄임 표기 금액(3일차는 1,000,000 골드의 줄임 표기)이 보이고, `Coin`은 골드 칸에서 골드 아이콘, 젬 칸에서 젬 아이콘(`UI_ic_gem.png`)이다.
- [x] Given `AttendanceManager`에 보상표가 연결되지 않은 상태, When Play를 누르면, Then Console에 원인을 적은 예외가 난다.
- [x] 세로 화면(1080×2400)에서 텍스트가 칸을 넘지 않는다.
