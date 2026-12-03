using UnityEngine;

// 맞은 자리에 랜덤한 오프셋을 더해 팩토리로 대미지 플로터를 띄우는 피드백
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private DamageFloaterFactory _factory;

    [Header("랜덤 오프셋")]
    [SerializeField] private float _offsetX = 0.3f;
    [SerializeField] private float _offsetY = 0.2f;

    public void Play(ClickInfo clickInfo)
    {
        // 1. 팩토리가 비어 있으면 조용히 넘기지 않고 알린다
        if (_factory == null)
        {
            Debug.LogError("DamageFloaterFeedback: DamageFloaterFactory가 연결되지 않았습니다.", this);
            return;
        }

        // 2. 맞은 자리에 랜덤 오프셋을 더한 위치를 구한다
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));
        ClickInfo offsetInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 3. 팩토리에서 플로터를 받아 연출을 시작하고, 끝나면 팩토리로 반납한다
        DamageFloater floater = _factory.Create(offsetInfo.HitPosition);
        if (floater == null)
        {
            return;
        }

        floater.Show(offsetInfo, _factory.Release);
    }
}
