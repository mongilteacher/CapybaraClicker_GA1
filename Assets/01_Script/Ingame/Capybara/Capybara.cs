using DG.Tweening;
using UnityEngine;


// 클릭을하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 대미지 {damage}");

        GameManager.Instance.AddGold(damage);

        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play();
        }

        // 3. Sound
        // 4. Camera
        // 5. Damage
        // 6. Fever
        // 10개 정도
    }
}
