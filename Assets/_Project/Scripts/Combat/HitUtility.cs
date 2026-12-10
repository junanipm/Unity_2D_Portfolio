using UnityEngine;

public static class HitUtility
{
    const float EffectLifetime = 0.32f;

    public static void Hit(IDamageable target, in DamageInfo info, PooledObject hitEffect)
    {
        target.TakeDamage(info);
        SpawnEffect(hitEffect, target.Position);
    }

    public static void SpawnEffect(PooledObject hitEffect, Vector3 position, float lifetime = EffectLifetime, bool randomRotation = true)
    {
        if(hitEffect == null)
            return;
        
        Quaternion rotation = randomRotation ? RandomZRotation() : Quaternion.identity;

        PooledObject effect = PoolManager.Spawn(hitEffect, position, rotation);
        effect.ReleaseAfter(lifetime);
    }

    public static Quaternion RandomZRotation() => Quaternion.Euler(0f, 0f, Random.Range(0f,360f));
}
