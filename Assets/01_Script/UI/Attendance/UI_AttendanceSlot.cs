using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 한 칸. 일차·금액·재화 아이콘을 표시한다
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;

    // "N일차", 줄임 표기 금액, 아이콘을 채운다
    public void Bind(int day, Currency reward, Sprite icon)
    {
        // 일차를 "N일차" 형식으로 적는다
        _dayText.text = $"{day}일차";

        // 금액은 큰 숫자 줄임 표기로 적는다
        _amountText.text = reward.ToFormattedString();

        // 재화 종류에 맞는 아이콘으로 바꾼다
        _coinImage.sprite = icon;
    }
}
