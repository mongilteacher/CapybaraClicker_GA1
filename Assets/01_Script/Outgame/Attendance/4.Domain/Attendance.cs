using System;
using System.Collections.Generic;

// 출석 보상표를 검사해 들고 있는 출석 엔티티 (수령 상태는 이슈 2에서 더한다)
public class Attendance : IReadOnlyAttendance
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    // 보상표를 검사하고 일차별 보상(Currency)으로 바꿔 들고 있는다
    public Attendance(IReadOnlyList<AttendanceRewardSpec> rewardSpecs)
    {
        throw new NotImplementedException();
    }

    // day일차(1~7)의 보상
    public Currency GetReward(int day)
    {
        throw new NotImplementedException();
    }
}
