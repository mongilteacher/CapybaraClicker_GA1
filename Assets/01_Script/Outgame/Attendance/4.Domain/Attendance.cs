using System;
using System.Collections.Generic;

// 출석 보상표를 검사해 들고 있는 출석 엔티티 (수령 상태는 이슈 2에서 더한다)
public class Attendance : IReadOnlyAttendance
{
    // 한 바퀴의 칸 수
    public const int DayCount = 7;

    // 1일차부터 차례로 담은 보상
    private readonly Currency[] _rewards;

    // 보상표를 검사하고 일차별 보상(Currency)으로 바꿔 들고 있는다
    public Attendance(IReadOnlyList<AttendanceRewardSpec> rewardSpecs)
    {
        // 보상표가 없으면 만들 수 없다
        if (rewardSpecs == null)
        {
            throw new ArgumentNullException(nameof(rewardSpecs), "출석 보상표가 없습니다.");
        }

        // 보상표는 한 바퀴의 칸 수만큼 있어야 한다
        if (rewardSpecs.Count != DayCount)
        {
            throw new ArgumentException($"출석 보상표는 {DayCount}줄이어야 합니다: {rewardSpecs.Count}줄", nameof(rewardSpecs));
        }

        // 줄마다 재화 종류와 금액으로 보상을 만든다
        _rewards = new Currency[rewardSpecs.Count];
        for (int i = 0; i < rewardSpecs.Count; i++)
        {
            // 칸 자리(0부터)를 일차(1부터)로 바꾼다
            int day = i + 1;

            // 빈 줄은 쓸 수 없다
            AttendanceRewardSpec spec = rewardSpecs[i];
            if (spec == null)
            {
                throw new ArgumentException($"[{day}일차] 보상 줄이 비어 있습니다.", nameof(rewardSpecs));
            }

            // 금액은 0보다 큰 유한한 숫자여야 한다 (NaN과 무한대도 막는다)
            if (!(spec.Amount > 0) || double.IsInfinity(spec.Amount))
            {
                throw new ArgumentException($"[{day}일차] 보상 금액은 0보다 큰 유한한 숫자여야 합니다: {spec.Amount}", nameof(rewardSpecs));
            }

            // 출석 보상은 골드나 젬만 줄 수 있다
            if (spec.CurrencyType != CurrencyType.Gold && spec.CurrencyType != CurrencyType.Gem)
            {
                throw new ArgumentException($"[{day}일차] 출석 보상은 골드나 젬이어야 합니다: {spec.CurrencyType}", nameof(rewardSpecs));
            }

            // 검사를 통과한 줄을 보상으로 바꿔 담는다
            _rewards[i] = new Currency(spec.CurrencyType, spec.Amount);
        }
    }

    // day일차(1~7)의 보상
    public Currency GetReward(int day)
    {
        // 1~7일차 밖이면 읽을 수 없다
        if (day < 1 || day > DayCount)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1 이상 {DayCount} 이하여야 합니다.");
        }

        // 일차는 1부터 세므로 하나 빼서 읽는다
        return _rewards[day - 1];
    }
}
