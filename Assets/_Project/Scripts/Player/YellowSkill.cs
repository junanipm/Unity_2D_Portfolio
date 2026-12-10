using System.Collections;
using UnityEngine;

public class YellowSkill : MonoBehaviour
{
    public PooledObject hitEffect;
    private float damage;
    private bool hasHit = false;
    private float hitTurm;
    private bool isCooldown = false;

    public void Init(float damage, float hitTurm)
    {
        this.damage = 0.5f* damage;
        this.hitTurm = hitTurm;
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if(hasHit) return;
        if(!collision.TryGetComponent(out IDamageable target) || !target.IsValidTarget())
            return;
        
        hasHit = true;
        target.TakeDamage(new DamageInfo(damage, 3f, transform.position));
        HitUtility.SpawnEffect(hitEffect, collision.ClosestPoint(transform.position), randomRotation: false);
        StartCoroutine(hitTurmCheck());
    }
    IEnumerator hitTurmCheck()
    {
        if(hasHit)
        {
            yield return new WaitForSeconds(hitTurm);
            hasHit = false;   
        }
    }
    void Destroy()
    {
        Destroy(gameObject);
    }
}
