using TMPro;
using UnityEngine;

// GameManager의 재화 변경 이벤트를 구독해 골드와 젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화가 바뀔 때마다 갱신하도록 구독한다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 시작 값을 한 번 표시한다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 남아 있으면 구독을 해제한다
        if (GameManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
        }
    }

    private void Refresh()
    {
        // 현재 골드는 줄여 적고 젬은 그대로 표시한다
        _goldText.text = CurrencyManager.Instance.Get(CurrencyType.Gold).ToFormattedString();
        _gemText.text = CurrencyManager.Instance.Get(CurrencyType.Gem).ToFormattedString();

        Currency gold = CurrencyManager.Instance.Get(CurrencyType.Gold);
    }
}
