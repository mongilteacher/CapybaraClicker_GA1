using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 보상표와 저장된 상태로 출석 엔티티를 만들고 읽기 전용으로 내주며, 수령을 저장하는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 출석이 바뀌었음을 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 받을 수 있는지 (_clock.Today로 판정)
    public bool CanClaim => _attendance.CanClaim(_clock.Today);

    // 보상표를 검사해 만든 출석
    private Attendance _attendance;

    // 오늘 날짜를 알려 주는 시계
    private IClock _clock;

    // 출석 상태를 저장하고 불러오는 저장소 (어디에 저장하는지는 몰라도 된다)
    private IAttendanceRepository _repository;

    // 보상표가 연결됐는지 확인하고 Attendance를 만든다
    protected override void Awake()
    {
        base.Awake();

        // 중복 인스턴스로 파괴될 객체라면 더 진행하지 않는다
        if (Instance != this)
        {
            return;
        }

        // 보상표가 연결되지 않았으면 만들 수 없다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException("AttendanceRewardTableSO가 연결되지 않았습니다.");
        }

        // 로그인한 이메일이 없으면(로그인 없이 GameScene을 바로 연 경우) 경고를 남기고 LoginScene을 연다
        string email = AccountManager.Instance != null ? AccountManager.Instance.Email : null;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning("로그인한 이메일이 없어 LoginScene을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일로 PlayerPrefs 저장소를 만든다
        _repository = new PlayerPrefsAttendanceRepository(email);

        // 저장된 날짜와 받은 칸 수를 불러온다
        DateTime? lastClaimDate = _repository.LoadLastClaimDate();
        int claimedCount = _repository.LoadClaimedCount();

        // 날짜가 없으면 기록이 없는 상태로 보고 0칸부터, 있으면 받은 칸 수를 0~7로 맞춘다
        claimedCount = lastClaimDate == null ? 0 : Mathf.Clamp(claimedCount, 0, Attendance.DayCount);

        // 보상표와 저장된 상태로 출석을 만든다 (잘못된 보상표는 Attendance가 예외로 알린다)
        _attendance = new Attendance(_rewardTable.Specs, claimedCount, lastClaimDate);

        // 오늘 날짜는 기기 현지 시계로 받는다 (구현체를 고르는 한 줄)
        _clock = new LocalClock();
    }

    // 출석을 읽기 전용으로 돌려준다
    public IReadOnlyAttendance Get()
    {
        // 들고 있는 출석을 읽기 전용으로 넘긴다
        return _attendance;
    }

    // 오늘 기준 day일차 칸의 상태 (UI가 오늘 날짜를 몰라도 되도록)
    public SlotState GetSlotState(int day)
    {
        // 시계의 오늘 날짜를 넘겨 칸 상태를 묻는다
        return _attendance.GetSlotState(day, _clock.Today);
    }

    // 받을 수 있으면 수령을 기록하고 OnAttendanceChanged로 알린다. 재화는 지급하지 않는다(유스케이스가 한다)
    public bool TryClaim(out Currency reward)
    {
        // 오늘 받을 수 없으면 알리지 않고 실패한다
        if (!_attendance.TryClaim(_clock.Today, out reward))
        {
            return false;
        }

        // 수령 기록을 저장한다
        _repository.Save(_attendance);

        // 수령을 기록했으니 바뀌었음을 알린다
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }
}
