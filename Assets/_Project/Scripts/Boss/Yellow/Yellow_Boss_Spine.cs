using UnityEngine;

public class Yellow_Boss_Spine : Yellow_Boss_Projectile
{
    [SerializeField] 
    float aimDegPerSec = 540f;
    private Transform targetPlayer;
    
    public float launchSpeed = 360f;
    public float initialDelay = 0.5f;
    public float lifeTime = 5f;

    AimThenLaunchMotion aim;

    private const float SpriteRotationOffset = -90f; 

    public void SetTarget(Transform target)
    {
        targetPlayer = target;
        aim = new AimThenLaunchMotion(target, aimDegPerSec, launchSpeed, SpriteRotationOffset);
        motion = aim;
    }

    public void StartAlignment() => aim?.StartAim();
    public void Launch()
    {
        aim?.Launch(transform);
        SetLifetime(lifeTime);
    }
    protected override void Move(float dt)
    {
        if (targetPlayer == null)
        {
            Destroy(gameObject);
            return;
        }
        base.Move(dt);
    }
}
