using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    private static PoolManager instance;
    private readonly Dictionary<PooledObject, ObjectPool<PooledObject>> pools = new();
    [SerializeField] private int maxPoolSize = 64;

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public static T Spawn<T>(T prefab, Vector3 position, Quaternion rotation) where T : PooledObject
    {
        var obj = instance.GetPool(prefab).Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.OnTakenFromPool();
        return (T)obj;
    }

    private ObjectPool<PooledObject> GetPool(PooledObject prefab)
    {
        if (pools.TryGetValue(prefab, out var pool)) return pool;
        ObjectPool<PooledObject> created = null;
        created = new ObjectPool<PooledObject>(
            createFunc:      () => { var o = Instantiate(prefab, transform); o.BindPool(created); return o; },
            actionOnGet:     o => o.gameObject.SetActive(true),
            actionOnRelease: o => o.gameObject.SetActive(false),
            actionOnDestroy: o => Destroy(o.gameObject),
            collectionCheck: false, defaultCapacity: 8, maxSize: maxPoolSize);
        pools.Add(prefab, created);
        return created;
    }

    
}