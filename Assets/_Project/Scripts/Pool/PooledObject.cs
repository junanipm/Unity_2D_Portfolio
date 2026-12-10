using UnityEngine;
using UnityEngine.Pool;
 

public class PooledObject : MonoBehaviour
{
    [SerializeField] private float autoReleaseTime = 0f;

    private IObjectPool<PooledObject> pool;
    private float releaseAt = float.MaxValue;

    private bool isReleased;

    internal void BindPool(IObjectPool<PooledObject> owner) => pool = owner;

    internal void OnTakenFromPool()

    {
        isReleased = false;
        releaseAt = autoReleaseTime > 0f ? Time.time + autoReleaseTime : float.MaxValue;
        OnSpawned();
    }

    protected virtual void Update()
    {
        if(Time.time >= releaseAt)
        {
            Release();
        }
    }
    public void ReleaseAfter(float seconds) => releaseAt = Time.time + seconds;
    public void Release()
    {
        if(isReleased) return;
        isReleased = true;
        OnDespawned();
        if(pool != null)
        {
            pool.Release(this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnSpawned()
    {
        
    }

    protected virtual void OnDespawned()
    {
        
    }
}
