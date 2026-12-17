using UnityEngine;

public class FinalBoss_Vertical : FinalBoss_Projectile
{   
    const float LaunchDelay = 0.8f;
    public float speed;
    public float lifeTime;

    private Vector2 direction;

    
    public void Init(int direction, bool isdelay)
    {
        
        if (direction < 0)
        {
            this.direction = Vector2.left;

            var scale = transform.localScale;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        else
        {
            this.direction = Vector2.right;

            var scale = transform.localScale;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        float delay = isdelay ? LaunchDelay : 0f;
        motion = new StraightMotion(this.direction, speed, delay, Space.Self);
        SetLifetime(delay + lifeTime);
    }
    

    
 

}
