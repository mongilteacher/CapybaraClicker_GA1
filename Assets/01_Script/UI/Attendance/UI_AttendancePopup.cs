using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 7칸에 보상을 채워 보여 주고, CloseButton으로 닫히는 출석 창
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    // 창을 켠다 (꺼져 있어도 밖에서 부를 수 있다)
    public void Open()
    {
        // 창 오브젝트를 켠다 (처음 켜질 때 Awake, 켜질 때마다 OnEnable이 불린다)
        gameObject.SetActive(true);
    }

    // 칸 수를 확인하고 닫기 버튼을 연결한다
    private void Awake()
    {
        // 칸이 한 바퀴의 칸 수만큼 연결돼 있어야 한다
        int count = _slots == null ? 0 : _slots.Length;
        if (count != Attendance.DayCount)
        {
            throw new InvalidOperationException($"출석 칸은 {Attendance.DayCount}개가 연결돼야 합니다: {count}개");
        }

        // 닫기 버튼을 누르면 창을 끄도록 연결한다
        _closeButton.onClick.AddListener(Close);
    }

    // OnAttendanceChanged를 구독한다
    private void Start()
    {
        // 출석이 바뀌면 다시 그리도록 매니저 이벤트를 구독한다
        AttendanceManager.Instance.OnAttendanceChanged += OnAttendanceChanged;
    }

    // OnAttendanceChanged 구독을 해제한다
    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= OnAttendanceChanged;
        }
    }

    // 7칸의 보상과 상태, ClaimButton, MessageText를 다시 그린다
    private void Refresh()
    {
        throw new NotImplementedException();
    }

    // ClaimButton을 눌렀을 때 ClaimAttendanceUseCase를 실행한다
    private void OnClaimButtonClicked()
    {
        throw new NotImplementedException();
    }

    // 출석이 바뀌었을 때 다시 그린다
    private void OnAttendanceChanged(IReadOnlyAttendance attendance)
    {
        throw new NotImplementedException();
    }

    // 켜질 때마다 7칸을 다시 채운다
    private void OnEnable()
    {
        // 매니저에서 출석을 읽는다
        IReadOnlyAttendance attendance = AttendanceManager.Instance.Get();

        // 칸마다 일차, 보상, 재화 아이콘을 채운다
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = attendance.GetReward(day);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slots[i].Bind(day, reward, icon);
        }
    }

    // 창을 끈다
    private void Close()
    {
        // 창 오브젝트를 끈다
        gameObject.SetActive(false);
    }
}
