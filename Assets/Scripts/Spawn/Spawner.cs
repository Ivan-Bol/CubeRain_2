using UnityEngine;
using UnityEngine.Pool;

public class Spawner <T> : MonoBehaviour where T : Item
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _maxSize;
    [SerializeField] private int _capacity;
    [SerializeField] private string _name;
    [SerializeField] private Data _data;
    
    protected ObjectPool<T> ItemPool;

    protected void Awake()
    {
        ItemPool = new ObjectPool<T>(
            createFunc: () => Instantiate(_prefab),
            actionOnGet: (item) => ActionOnGet(item),
            actionOnRelease: (item) => ActionOnRelease(item),
            actionOnDestroy: (item) => ActionOnDestroy(item),
            collectionCheck: true,
            defaultCapacity: _capacity,
            maxSize: _maxSize);

        _data.GetItemName(_name);
    }

    protected virtual void ActionOnGet(T item)
    {
        item.gameObject.SetActive(true);
        _data.GetPoolCount(ItemPool.CountAll);
        _data.IncreaseSpawnedValue();
        _data.ChangeActiveValue(ItemPool.CountActive);
    }

    protected virtual void ActionOnRelease(T item)
    {
        item.gameObject.SetActive(false);
        _data.ChangeActiveValue(ItemPool.CountActive);
    }

    public virtual void GetItem(Vector3 position)
    {
        ItemPool.Get().Initialize(position);
    }

    protected virtual void ReleaseItem(T item)
    {
        ItemPool.Release(item);
    }

    protected void ActionOnDestroy(T item)
    {
        Destroy(item.gameObject);
    }
}