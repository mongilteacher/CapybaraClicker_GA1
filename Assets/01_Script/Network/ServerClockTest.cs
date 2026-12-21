using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ServerClockTest : MonoBehaviour
{
    private async void Start()
    {
        DateTime now = DateTime.Now;
        Debug.Log($"기기: {now}");

        bool synced = await ServerClock.SyncAsync();
        if (!synced)
        {
            Debug.LogError("서버 시간 동기화에 실패했습니다.");
            return;
        }

        DateTime serverNow = ServerClock.Now;
        Debug.Log($"서버: {serverNow}");


        await UniTask.Delay(2154); // 약 2초가량 쉰다.

        //await ServerClock.SyncAsync();  // 매번 서버와 동기화 해야한다.
        DateTime serverNow2 = ServerClock.Now;
        Debug.Log($"서버: {serverNow2}");

    }


}
