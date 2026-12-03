using DG.Tweening;
using UnityEngine;


// 클릭을하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        Debug.Log($"카피바라를 때렸다! 대미지 {damage}");

        // 1. 클릭 정보를 만든다
        ClickInfo clickInfo = new ClickInfo(damage, hitPosition, clickType);

        // 2. 골드를 올린다
        GameManager.Instance.AddGold(damage);

        // 3. 피드백에 클릭 정보를 전달해 재생한다
        _feedbackContainer.PlayAll(clickInfo);

        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
        // 10개 정도
    }
}
