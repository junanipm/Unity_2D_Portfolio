using UnityEngine;

public class Yellow_Boss_Sphere : Yellow_Boss_Projectile
{
    Transform target;
    public float speed = 5f;
    public float lifeTime = 3f;

    [SerializeField]
    GameObject explosion;
    public AudioClip audioClip;

 
    protected override void Move(float dt)
    {
        if (target != null)
        {
            Vector3 direction = (target.position - transform.position).normalized;

            transform.position += direction * speed * dt;
        }
    }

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
        target = playerTransform;
        SetLifetime(lifeTime);
        

    }

}
