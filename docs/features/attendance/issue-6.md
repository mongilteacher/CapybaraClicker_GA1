# 이슈 6. 게임에 들어오면 출석 창 자동으로 열기

- 근거 문서: `issues.md`의 이슈 6, `prd.md`(ADR-8), `spec-fixed.md`
- 상태: 시나리오 승인
- 테스트 파일: 없음 (EditMode 완료 조건 없음)

## 시그니처

이 이슈는 새 클래스·파일·public 멤버를 더하지 않는다. 바뀌는 것은 이미 있는 `UI_AttendanceButton.Start`의 동작 하나다.

| 파일 | 종류 | 새로 만듦·고침 |
| --- | --- | --- |
| `Assets/01_Script/UI/Attendance/UI_AttendanceButton.cs` | MonoBehaviour (UI) | 고침 (`Start` 동작만, 선언은 그대로) |

### 현재 코드 상태

`UI_AttendanceButton`은 이미 코드에 있다(이슈 1에서 만듦). 필드 `_button`, `_popup`, 메서드 `Start`(private), `OnButtonClicked`(private)가 있다.

- `Start`는 stub이 아니라 구현돼 있다. 지금은 `_button.onClick.AddListener(OnButtonClicked)`로 버튼 클릭만 연결한다.
- 클래스 위 주석이 "자동 열기는 이슈 6"이라고 적고 있어, 구현 때 이 주석도 맞게 고친다.
- 자동 열기(`AttendanceManager.CanClaim` 확인)는 아직 없다.

### `UI_AttendanceButton` (선언은 그대로, 동작만 바뀜)

```csharp
// HUD의 AttendanceButton에 붙어, 누르면 출석 창을 열고 게임에 들어올 때 받을 보상이 있으면 자동으로 연다
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    // 버튼 클릭을 연결하고, 받을 수 있으면 출석 창을 한 번 자동으로 연다
    private void Start();

    // 출석 창을 연다 (바뀌지 않음)
    private void OnButtonClicked();
}
```

### 바뀌는 동작

- `Start`: 클릭 연결 뒤, `AttendanceManager.Instance.CanClaim`이 참이면 `_popup.Open()`을 한 번 부른다. 거짓이면 열지 않는다.
- 자동 열기는 `Start`에서만 확인한다. 팝업을 닫은 뒤에는 다시 확인하지 않으므로 같은 플레이 중 저절로 다시 열리지 않는다(HUD 버튼 클릭은 `OnButtonClicked`로 그대로 열린다).
- 다음 로그인 때는 GameScene이 새로 로드되어 `Start`가 다시 실행되므로, 그때 받을 수 있는 상태인지 다시 판정된다.
- 판정은 매니저의 `CanClaim`이 한다. UI는 규칙을 계산하지 않는다.

### 실패하는 경우

| 멤버 | 조건 | 결과 |
| --- | --- | --- |
| `UI_AttendanceButton.Start` | 오늘 이미 받음 (`CanClaim` 거짓) | 팝업을 열지 않는다 |
| `UI_AttendanceButton.Start` | `_popup` 또는 `_button`이 연결되지 않음 | 새로 처리하지 않는다 (이슈 1의 동작 그대로) |

### 정하면서 내린 판단

- 새 public 클래스·파일·이름이 없다. `new_names`는 비어 있다.
- 로그인 없이 GameScene을 연 경우(`AttendanceManager.Awake`가 LoginScene으로 보내고 `_attendance`가 비어 있음)는 이슈 3의 범위다. 이 이슈는 이 경우를 따로 다루지 않는다.

## 테스트 시나리오

EditMode 완료 조건 없음

## 완료 조건 대조

| 이슈의 EditMode 완료 조건 | 시나리오 |
| --- | --- |
| 없음 (받을 수 있는지의 판정은 이슈 2·4·5의 테스트로 확인했다) | EditMode 완료 조건 없음 |

## Play로 확인

- [x] Given 오늘 아직 받지 않은 계정, When 로그인해 GameScene에 들어오면, Then 출석 창이 자동으로 열려 있다.
- [x] Given 오늘 이미 받은 계정, When 로그인해 GameScene에 들어오면, Then 출석 창이 열리지 않는다.
- [x] Given 자동으로 열린 창, When 받지 않고 `CloseButton`으로 닫으면, Then 같은 플레이 중에는 다시 저절로 열리지 않고, HUD 버튼으로는 열 수 있다.
- [x] Given 자동으로 열린 창에서 보상을 받은 계정, When 다시 로그인해 들어오면, Then 창이 열리지 않는다.
