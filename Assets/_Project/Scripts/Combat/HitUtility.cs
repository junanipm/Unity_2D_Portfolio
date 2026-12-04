using UnityEngine;

public static class HitUtility
{
    const float EffectLifetime = 0.32f;

    public static void Hit(IDamageable target, in DamageInfo info, GameObject hitEffect)
    {
        target.TakeDamage(info);
        SpawnEffect(hitEffect, target.Position);
    }

    public static void SpawnEffect(GameObject hitEffect, Vector3 position)
    {
        if(hitEffect == null)
            return;
        
        GameObject effect = Object.Instantiate(hitEffect, position, RandomZRotation());
        Object.Destroy(effect, EffectLifetime);
    }

    public static Quaternion RandomZRotation() => Quaternion.Euler(0f, 0f, Random.Range(0f,360f));
}
