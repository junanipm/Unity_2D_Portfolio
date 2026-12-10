using Unity.VisualScripting;
using UnityEngine;


public class Projectile : PooledObject
{
    public float speed = 25f;
    public PooledObject hitEffect;
    public float lifeTime = 2f;

    private float damage;
    private bool hasHit = false;
    private Vector2 direction;

    
    public void Init(float damage, Vector2 direction)
    {
        this.damage = damage;
        this.direction = direction.normalized;

        if(direction.x <0)
        {
            var scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        else
        {
            var scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        ReleaseAfter(lifeTime);
    }

    protected override void Update()
    {
        base.Update();
        transform.Translate(direction*speed*Time.deltaTime);
    }
    protected override void OnSpawned()
    {
        hasHit = false;
    }
    

    void OnTriggerEnter2D(Collider2D other)
    {
        if(hasHit) return;
        if(!other.TryGetComponent(out IDamageable target) || !target.IsValidTarget()) return;


        hasHit = true;
        target.TakeDamage(new DamageInfo(damage, 3f, transform.position));
        HitUtility.SpawnEffect(hitEffect, other.ClosestPoint(transform.position), randomRotation: false);
        Release();

    }
}