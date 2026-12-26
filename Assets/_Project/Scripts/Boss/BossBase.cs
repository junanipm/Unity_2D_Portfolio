using UnityEngine;
using UnityEngine.UI;

public abstract class BossBase : MonoBehaviour, IDamageable
{
    [Header("보스 체력")]
    [SerializeField] protected float bossMaxHP = 500;
    [SerializeField] protected float bossCurrentHP = 500;
    public Slider bossHPSlider;

    public bool IsAlive => bossCurrentHP > 0;
    public Vector3 Position => transform.position;

    protected virtual void Start()
    {
        UpdateHPBar();
    }

    public void TakeDamage(in DamageInfo info)
    {
        if (!IsAlive) return; 

        bossCurrentHP = Mathf.Max(0, bossCurrentHP - info.Amount);
        UpdateHPBar();

        if (!IsAlive) BossClear();
    }

    private void UpdateHPBar()
    {
        bossHPSlider.maxValue = bossMaxHP;
        bossHPSlider.value = bossCurrentHP;
    }

    protected void ClearAttacks()
    {
        foreach (GameObject attack in GameObject.FindGameObjectsWithTag("BossAttack"))
            Destroy(attack);
    }
    
    protected abstract void BossClear();
}
