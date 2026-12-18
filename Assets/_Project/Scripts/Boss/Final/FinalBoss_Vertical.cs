using UnityEngine;

public class FinalBoss_Vertical : FinalBoss_Projectile
{   
    const float LaunchDelay = 0.8f;
    public float speed;
    public float lifeTime;

    private Vector2 direction;

    
    public void Init(int direction, bool isdelay)
    {
        this.direction = direction < 0 ? Vector2.left : Vector2.right;
        Init(direction);   // 부모(FinalBoss_Projectile)의 반전을 그대로 사용
        
        float delay = isdelay ? LaunchDelay : 0f;
        motion = new StraightMotion(this.direction, speed, delay, Space.Self);
        SetLifetime(delay + lifeTime);
    }
    

    
 

}
