using System;
using UnityEngine;

// 보상표로 출석 엔티티를 만들고 읽기 전용으로 내주는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 출석이 바뀌었음을 알린다 (매니저는 누가 듣는지 모른다)
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 오늘 받을 수 있는지 (_clock.Today로 판정)
    public bool CanClaim => throw new NotImplementedException();

    // 보상표를 검사해 만든 출석
    private Attendance _attendance;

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

        // 보상표로 출석을 만든다 (잘못된 보상표는 Attendance가 예외로 알린다)
        _attendance = new Attendance(_rewardTable.Specs);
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
        throw new NotImplementedException();
    }

    // 받을 수 있으면 수령을 기록하고 OnAttendanceChanged로 알린다. 재화는 지급하지 않는다(유스케이스가 한다)
    public bool TryClaim(out Currency reward)
    {
        throw new NotImplementedException();
    }
}
