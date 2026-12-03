using Lean.Pool;
using UnityEngine;

// 프리팹 하나를 소유하고 LeanPool로 생성·반납을 맡는 제네릭 팩토리 기반 클래스
public abstract class ObjectFactory<T> : MonoBehaviour where T : Component
{
    [Header("참조")]
    [SerializeField] private T _prefab;

    public T Create(Vector3 position)
    {
        // 1. 프리팹이 비어 있으면 조용히 넘기지 않고 알린다
        if (_prefab == null)
        {
            Debug.LogError($"{GetType().Name}: 프리팹이 연결되지 않았습니다.", this);
            return null;
        }

        // 2. 풀에서 꺼내거나 없으면 새로 만들어 지정한 위치에 둔다
        return LeanPool.Spawn(_prefab, position, Quaternion.identity);
    }

    public void Release(T instance)
    {
        // 바로 풀로 돌려보낸다
        LeanPool.Despawn(instance);
    }

    public void Release(T instance, float delay)
    {
        // delay초 뒤에 풀로 돌려보낸다
        LeanPool.Despawn(instance, delay);
    }
}
