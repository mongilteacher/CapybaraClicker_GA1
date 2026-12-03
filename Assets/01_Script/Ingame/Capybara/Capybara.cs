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

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 대미지 {damage}");

        GameManager.Instance.AddGold(damage);

        _feedbackContainer.PlayAll();

        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
        // 10개 정도
    }
}
