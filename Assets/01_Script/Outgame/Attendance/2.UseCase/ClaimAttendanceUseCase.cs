using System;

// 출석 기록과 재화 지급을 정해진 순서(기록 먼저, 지급 나중)로 묶은 유스케이스
public class ClaimAttendanceUseCase
{
    // 오늘 받을 수 있는지 (UI의 ClaimButton 상태)
    public bool CanExecute()
    {
        throw new NotImplementedException();
    }

    // 다시 확인한 뒤 AttendanceManager.TryClaim → CurrencyManager.Add 순서로 실행하고 성공 여부를 돌려준다
    public bool Execute()
    {
        throw new NotImplementedException();
    }
}
