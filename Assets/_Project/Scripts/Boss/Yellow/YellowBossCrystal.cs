using System.Collections;
using UnityEngine;

// 옐로 보스의 크리스탈. 맞고 깨지기만 하면 되므로 IDamageable만 구현한다
public class YellowBossCrystal : MonoBehaviour, IDamageable
{
    private static readonly string[] BreakTriggers = { "Break00", "Break01", "Break02" };

    [SerializeField] private float hp = 150f;
    [SerializeField] private float[] breakAt = { 100f, 50f, 0f };   // 이 체력 이하가 되면 금이 간다
    [SerializeField] private AudioClip audioClip;

    private YellowBossCombat boss;
    private Animator animator;
    private int nextBreak;   // 다음에 재생할 금 가는 단계

    public bool IsAlive => hp > 0;
    public Vector3 Position => transform.position;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        boss = GameObject.Find("YellowBoss").GetComponent<YellowBossCombat>();
    }

    public void TakeDamage(in DamageInfo info)
    {
        if (!IsAlive) return;

        hp -= info.Amount;
        PlayBreakAnimation();

        if (!IsAlive) StartCoroutine(BreakAndRemove());
    }

    // 넘어선 단계를 순서대로 한 번씩만 재생한다
    private void PlayBreakAnimation()
    {
        while (nextBreak < breakAt.Length && hp <= breakAt[nextBreak])
        {
            animator.SetTrigger(BreakTriggers[nextBreak]);
            nextBreak++;
        }
    }

    private IEnumerator BreakAndRemove()
    {
        gameObject.layer = 11;
        SoundManager.Instance.SFXPlay("crystal", audioClip);

        yield return Wait.Seconds(1f);

        boss.OnCrystalBroken();
        Destroy(gameObject);
    }
}