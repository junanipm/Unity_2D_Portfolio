using UnityEngine;

public class FinalBoss_Projectile : HostileProjectile
{
 
    public void Init(int direction)
    {
        transform.FaceX(direction, false);
    }

}
