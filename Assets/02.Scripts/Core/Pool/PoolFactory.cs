using UnityEngine;
using UnityEngine.Pool;

// 프리팹을 풀에 모아 두고 꺼내 주고 돌려받는 팩토리의 기반 클래스
public abstract class PoolFactory<T> : MonoBehaviour where T : Component
{
    [Header("풀링")]
    [SerializeField] private T _prefab;
    [SerializeField] private int _defaultCapacity = 10;
    [SerializeField] private int _maxSize = 50;

    private ObjectPool<T> _pool;

    protected virtual void Awake()
    {
        // 프리팹 칸이 비어 있으면 알린다
        if (_prefab == null)
        {
            Debug.LogError($"{GetType().Name}: Prefab 칸이 비어 있습니다. 풀링할 프리팹을 연결하세요.", this);
        }

        // 만들기, 꺼내기, 돌려받기, 버리기 방법을 정해 풀을 만든다
        _pool = new ObjectPool<T>(
            CreateItem,
            item => item.gameObject.SetActive(true),
            item => item.gameObject.SetActive(false),
            item => Destroy(item.gameObject),
            true,
            _defaultCapacity,
            _maxSize);
    }

    // 풀에서 하나를 꺼내 켠다
    protected T Get()
    {
        return _pool.Get();
    }

    // 다 쓴 것을 꺼서 풀에 돌려놓는다
    public void Release(T item)
    {
        _pool.Release(item);
    }

    // 풀이 비었을 때 새로 만든 것을 준비시킨다
    protected abstract void OnCreated(T item);

    private T CreateItem()
    {
        // 팩토리 아래에 새로 만들고 준비시킨다
        T item = Instantiate(_prefab, transform);
        OnCreated(item);
        return item;
    }
}
