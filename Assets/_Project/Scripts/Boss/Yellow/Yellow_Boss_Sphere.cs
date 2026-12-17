using UnityEngine;

public class Yellow_Boss_Sphere : Yellow_Boss_Projectile
{
    
    public float speed = 5f;
    public float lifeTime = 3f;
    [SerializeField] 
    float maxTurnDegPerSec = 0f;

    [SerializeField]
    GameObject explosion;
    public AudioClip audioClip;


    protected override void OnHitPlayer() => Explode();
    protected override void OnExpire() => Explode();

    void Explode()
    {
        SoundManager.instance.SFXPlay("Explode", audioClip);
        GameObject spExplosion = Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(spExplosion, 1f);
        Destroy(gameObject);
    }

    public void SetTarget(Transform playerTransform)
    {    
        motion = new HomingMotion(playerTransform, transform.position, speed, maxTurnDegPerSec);
        SetLifetime(lifeTime);
    }

}
