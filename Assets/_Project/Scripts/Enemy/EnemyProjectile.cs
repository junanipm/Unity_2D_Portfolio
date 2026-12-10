using UnityEngine;

public class EnemyProjectile : HostileProjectile
{
 
    public float speed = 25f;
    public float lifeTime = 2f;

    protected Vector2 direction;
    

    protected override void Move(float dt)
    {
        transform.Translate(direction * speed * dt);
    }

    public virtual void Init(float damage, Vector2 direction)
    {
        SetDamage(damage);
        this.direction = direction.normalized;

        if(direction.x >0)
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
        SetLifetime(lifeTime);
    }

}
