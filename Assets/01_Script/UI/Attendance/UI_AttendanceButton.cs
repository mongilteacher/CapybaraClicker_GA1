using UnityEngine;
using UnityEngine.UI;

// HUD의 AttendanceButton에 붙어, 누르면 출석 창을 연다 (자동 열기는 이슈 6)
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    // 버튼 클릭을 연결한다
    private void Start()
    {
        // 누르면 출석 창을 열도록 연결한다
        _button.onClick.AddListener(OnButtonClicked);
    }

    // 출석 창을 연다
    private void OnButtonClicked()
    {
        // 꺼져 있는 출석 창을 켠다
        _popup.Open();
    }
}
