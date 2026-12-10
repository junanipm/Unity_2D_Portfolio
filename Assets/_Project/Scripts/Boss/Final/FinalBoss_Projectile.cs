using UnityEngine;

public class FinalBoss_Projectile : HostileProjectile
{
 
    public void Init(int direction)
    {
        if (direction < 0)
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
    }

}
