using System;
using UnityEngine;
using UnityEngine.UI;

// 7칸에 보상을 채워 보여 주고, CloseButton으로 닫히는 출석 창
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    // 창을 켠다 (꺼져 있어도 밖에서 부를 수 있다)
    public void Open()
    {
        throw new NotImplementedException();
    }

    // 칸 수를 확인하고 닫기 버튼을 연결한다
    private void Awake()
    {
        throw new NotImplementedException();
    }

    // 켜질 때마다 7칸을 다시 채운다
    private void OnEnable()
    {
        throw new NotImplementedException();
    }

    // 창을 끈다
    private void Close()
    {
        throw new NotImplementedException();
    }
}
