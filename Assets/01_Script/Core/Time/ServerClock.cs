using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버 시각을 한 번 받아 두고, 기기 시계 대신 경과 시간만 더해 서버 기준 현재 시각을 알려 주는 정적 클래스
public static class ServerClock
{
    // 서버로부터 읽어온 시간 (서버의 시간대 오프셋을 그대로 유지한다)
    private static DateTimeOffset _serverTime;

    // 서버 시간을 받은 순간의 게임 실행 후 경과 초
    private static double _receivedAt;

    // 서버와 한 번이라도 동기화에 성공했는지
    public static bool IsSynced { get; private set; }

    // 서버 기준 현재 시각 (서버 시간대의 벽시계 시각, 동기화 전에는 사용할 수 없다)
    public static DateTime Now
    {
        get
        {
            // 동기화 전에 읽으면 기기 시계로 대신하지 않고 예외로 알린다
            if (!IsSynced)
            {
                throw new InvalidOperationException("서버 시간과 동기화되지 않았습니다. SyncAsync를 먼저 호출하세요.");
            }

            // 받은 시각에 그 뒤 흐른 시간을 더한다
            double elapsed = Time.realtimeSinceStartupAsDouble - _receivedAt;
            return _serverTime.AddSeconds(elapsed).DateTime;
        }
    }

    // 서버 기준 오늘 날짜 (시각은 버린다)
    public static DateTime Today => Now.Date;

    // 서버에 현재 시각을 물어 동기화한다. 성공하면 true, 실패하면 이전 상태를 유지하고 false
    public static async UniTask<bool> SyncAsync()
    {
        // 1. 요청을 보내기 직전 시각을 기록한다
        double sentAt = Time.realtimeSinceStartupAsDouble;

        // 2. 서버에 시각을 요청한다
        ServerResponse res = await ServerApi.GetAsync("/time");

        // 3. 응답을 받은 시각을 기록한다 (게임을 실행하고 나서 몇 초가 지났는지)
        double receivedAt = Time.realtimeSinceStartupAsDouble;

        // 4. 요청이 실패했으면 이전 동기화 상태를 그대로 둔다
        if (!res.IsSuccess)
        {
            Debug.LogWarning($"서버 시간 동기화에 실패했습니다. (상태 코드: {res.StatusCode})");
            return false;
        }

        // 5. 응답 JSON에서 서버 시각 문자열을 꺼내 오프셋까지 읽는다
        ServerTime serverTime = JsonUtility.FromJson<ServerTime>(res.Body);
        if (serverTime == null || !DateTimeOffset.TryParse(serverTime.now, out DateTimeOffset parsed))
        {
            Debug.LogWarning($"서버 시간 응답을 읽지 못했습니다: {res.Body}");
            return false;
        }

        // 6. 서버가 시각을 만든 순간은 요청과 응답 사이의 중간쯤이므로, 왕복 시간의 절반만큼 흐른 것으로 본다
        double halfRoundTrip = (receivedAt - sentAt) * 0.5;
        _serverTime = parsed.AddSeconds(halfRoundTrip);
        _receivedAt = receivedAt;
        IsSynced = true;

        return true;
    }
}
