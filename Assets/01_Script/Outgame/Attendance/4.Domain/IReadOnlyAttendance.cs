// 출석을 읽기만 하는 약속. UI는 이것으로 표시만 한다
public interface IReadOnlyAttendance
{
    // day일차(1~7)의 보상
    Currency GetReward(int day);
}
