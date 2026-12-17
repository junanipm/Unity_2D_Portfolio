using UnityEngine;


public abstract class HostileProjectile : MonoBehaviour
{
    [SerializeField]
    protected float damage;
    [SerializeField]
    private bool destroyOnHit = false;

    protected IProjectileMotion motion;

    protected bool hasHit;
    private float dieAt = float.MaxValue;

    public void SetDamage(float value) => damage = value;
    protected void SetLifetime(float seconds) => dieAt = Time.time + seconds;
    protected virtual void OnEnable() => hasHit = false;
    
    protected virtual void Update()
    {
        if(Time.time >= dieAt)
        {
            OnExpire();
            return;
        }
        Move(Time.deltaTime);
    }

    protected virtual void Move(float dt) => motion?.Tick(transform, dt);

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if(hasHit || !other.CompareTag("Player")) return;
        if(!other.TryGetComponent(out PlayerCombat player)) return;

        hasHit = true;
        player.TakeDamage(transform.position, damage);
        OnHitPlayer();

        if (destroyOnHit) Destroy(gameObject);
    }

    protected virtual void OnHitPlayer() {}
    protected virtual void OnExpire() => Destroy(gameObject);
}
