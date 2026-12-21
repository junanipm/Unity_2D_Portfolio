using UnityEngine;

public class Explosion : HostileProjectile
{
    public AudioClip audioClip;

    public void Init(float damage)
    {
        SetDamage(damage);
    }
    void Destroy()
    {
        Destroy(gameObject);
    }
    
    public virtual void EnemySoundPlay()
    {
        SoundManager.Instance.SFXPlay("Attack", audioClip);
    }
}
