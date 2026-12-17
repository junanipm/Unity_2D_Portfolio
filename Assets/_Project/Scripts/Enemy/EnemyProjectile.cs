using UnityEngine;

public class EnemyProjectile : HostileProjectile
{
    [SerializeField] 
    bool spriteFacesRight = false;

    public float speed = 25f;
    public float lifeTime = 2f;

    protected Vector2 direction;
    

    
    public virtual void Init(float damage, Vector2 direction)
    {
       

        SetDamage(damage);
        this.direction = direction.normalized;

        transform.FaceX(direction.x, spriteFacesRight);
        motion = new StraightMotion(this.direction, speed, 0f, Space.Self);
        SetLifetime(lifeTime);
    }

}
