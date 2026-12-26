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
        if (!IsAlive) return;          // 이미 죽었으면 무시

        bossCurrentHP = Mathf.Max(0, bossCurrentHP - info.Amount);
        UpdateHPBar();

        if (!IsAlive) BossClear();
    }

    private void UpdateHPBar()
    {
        bossHPSlider.maxValue = bossMaxHP;
        bossHPSlider.value = bossCurrentHP;
    }

    // 죽었을 때 할 일은 보스마다 다르다
    protected abstract void BossClear();
}
