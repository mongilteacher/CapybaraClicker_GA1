using UnityEngine;

// 클릭한 자리에 팩토리로 파티클 이펙트를 꺼내 재생하는 피드백
public class EffectFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private EffectFactory _factory;

    [Header("조절값")]
    [SerializeField] private float _zPosition = 0f;

    public void Play(ClickInfo clickInfo)
    {
        // 1. 팩토리가 비어 있으면 조용히 넘기지 않고 알린다
        if (_factory == null)
        {
            Debug.LogError("EffectFeedback: EffectFactory가 연결되지 않았습니다.", this);
            return;
        }

        // 2. 맞은 자리에 이펙트를 꺼낸다
        Vector3 position = new Vector3(clickInfo.HitPosition.x, clickInfo.HitPosition.y, _zPosition);
        ParticleSystem effect = _factory.Create(position);
        if (effect == null)
        {
            return;
        }

        // 3. 재사용된 파티클이 이전 재생 흔적 없이 처음부터 재생되게 한다
        effect.Clear();
        effect.Play();

        // 4. 재생이 끝날 즈음 팩토리로 반납한다
        ParticleSystem.MainModule main = effect.main;
        float lifetime = main.duration + main.startLifetime.constantMax;
        _factory.Release(effect, lifetime);
    }
}
