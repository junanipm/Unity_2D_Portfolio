using UnityEngine;
using UnityEngine.AI;

public class Projectile : MonoBehaviour
{
    public float speed = 25f;
    public float lifeTime = 2f;

    private float damage;
    private bool hasHit = false;
    private Vector2 direction;

    public GameObject hitEffect;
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
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(hasHit) return;
        if(!other.TryGetComponent(out IDamageable target) || !target.IsValidTarget()) return;

        hasHit = true;
        target.TakeDamage(new DamageInfo(damage, 3f, transform.position));
        HitUtility.SpawnEffect(hitEffect, other.ClosestPoint(transform.position), randomRotation: false);
        Destroy(gameObject);
    }
}