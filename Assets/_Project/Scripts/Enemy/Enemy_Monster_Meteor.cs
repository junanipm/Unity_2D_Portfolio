using UnityEngine;

public class Enemy_Monster_Meteor : EnemyProjectile
{
    
    public override void Init(float damage, Vector2 direction)
    {
        this.damage = damage;
        this.direction = direction.normalized;

        if (direction.x > 0)
        {
            var scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        else
        {
            var scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        motion = new StraightMotion(this.direction, speed, 0f, Space.Self);
        
        SetLifetime(lifeTime);
    }

}
