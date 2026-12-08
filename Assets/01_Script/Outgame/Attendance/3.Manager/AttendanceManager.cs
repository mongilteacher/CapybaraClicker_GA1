using System;
using UnityEngine;

// 보상표로 출석 엔티티를 만들고 읽기 전용으로 내주는 매니저
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    // 보상표가 연결됐는지 확인하고 Attendance를 만든다
    protected override void Awake()
    {
        throw new NotImplementedException();
    }

    // 출석을 읽기 전용으로 돌려준다
    public IReadOnlyAttendance Get()
    {
        throw new NotImplementedException();
    }
}
