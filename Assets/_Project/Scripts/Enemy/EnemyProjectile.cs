using Unity.VisualScripting;
using UnityEngine;

public class EnemyProjectile : HostileProjectile
{
 
    public float speed = 25f;
    public float lifeTime = 2f;

    protected Vector2 direction;
    

    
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
        motion = new StraightMotion(this.direction, speed, 0f, Space.Self);
        SetLifetime(lifeTime);
    }

}
