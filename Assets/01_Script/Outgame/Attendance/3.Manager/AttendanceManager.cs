using System;
using UnityEngine;

// 보상표로 출석 엔티티를 만들고 읽기 전용으로 내주는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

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
}
