using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    public static T Instance { get ; private set;}

    protected virtual bool Persistent => true;

    protected virtual void Awake()
    {
        if(Instance != null &&  Instance != this)
        {
            RemoveDuplicate();
            return;
        }

        Instance = (T)this;
        if(Persistent) DontDestroyOnLoad(gameObject);
        OnInitialize();
    }

    protected virtual void OnDestroy()
    {
        if(Instance == this)
        {
            OnRelease();
            Instance = null;
        }
    }
    protected virtual void RemoveDuplicate() => Destroy(gameObject);
    protected virtual void OnInitialize() {}
    protected virtual void OnRelease() {}
}
