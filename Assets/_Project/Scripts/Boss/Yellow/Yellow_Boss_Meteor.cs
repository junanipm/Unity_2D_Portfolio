using UnityEngine;

public class Yellow_Boss_Meteor : Yellow_Boss_Projectile
{
    private Vector3 initialDirection;
    public float projectileSpeed = 10f;
    [SerializeField]
    GameObject explosion;
    [SerializeField]
    GameObject meteorFire;
    public int meteorType = 0;
    public AudioClip audioClip;
    
    public void SetTarget(Vector3 target)
    {
 
 
        initialDirection = (target - transform.position).normalized;
    }
    protected override void Move(float dt)
    {
 
 
        transform.position += initialDirection * projectileSpeed * dt;

    }
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        base.OnTriggerEnter2D(other);           // 플레이어 피격은 기반 클래스가
        if (!hasHit && other.CompareTag("Ground")) { hasHit = true; LandOnGround(); }
        
    }
    protected override void OnHitPlayer()
    {
        SoundManager.instance.SFXPlay("Explode", audioClip);
        GameObject m_explosion = Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(m_explosion, 1f);
        Destroy(gameObject);
    }
    void LandOnGround()
    {
        SoundManager.instance.SFXPlay("Explode", audioClip);
        GameObject m_explosion = Instantiate(explosion, transform.position + new Vector3(0, 1, 0), Quaternion.identity);
        Destroy(m_explosion, 1f);

        if (meteorType != 0)
        {
            GameObject m_Fire = Instantiate(meteorFire, new Vector3(transform.position.x, -4.7f, 0), Quaternion.identity);
            Destroy(m_Fire, 3f);
        }

        Destroy(gameObject);
    }
}
