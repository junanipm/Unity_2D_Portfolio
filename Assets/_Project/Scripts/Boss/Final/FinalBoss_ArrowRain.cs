using UnityEngine;

public class FinalBoss_ArrowRain : FinalBoss_Projectile
{
 
    public float speed;

    Animator animator;
    CapsuleCollider2D capCol;

    void Start()
    {
        animator = GetComponent<Animator>();
        capCol = GetComponent<CapsuleCollider2D>();
        
        float delay = Random.Range(0.5f, 4.5f);
        float landY = Random.Range(-5.1f, -4.3f);
        motion = new FallMotion(delay, speed, landY, arrowLanding);
    }

   
    void arrowLanding()
    {

        capCol.enabled = false;

        int landingInt = UnityEngine.Random.Range(0, 2);
        if (landingInt == 0)
        {
            animator.SetTrigger("Landing00");
        }
        else
        {
            animator.SetTrigger("Landing01");
        }


        SetLifetime(1.5f);
    }

}
