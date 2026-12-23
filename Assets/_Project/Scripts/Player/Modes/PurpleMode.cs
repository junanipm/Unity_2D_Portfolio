using System.Collections;
using UnityEngine;

public class PurpleMode : CombatMode
{
    private const float FullChargeTime = 2f;
    // 차지 단계별 배율: 0단계(부족), 1단계(절반), 2단계(완충)
    private static readonly float[] ChargeMultipliers = { 0f, 4f, 8f };

    private float chargeStartTime;
    private Coroutine chargeRoutine;

    public bool IsCharging { get; private set; }

    public PurpleMode(PlayerCombat player) : base(player) { }

    public override float AttackMultiplier => 3.5f;
    public override PooledObject HitEffect => player.smashHitEffect;
    public override bool HasSuperArmor => true;
    protected override bool CanAttack => !player.isAttacking;

    public override void OnSkillPressed()
    {
        if (!player.TryUseSkill(PlayerState.Purple)) return;

        IsCharging = true;
        player.isSkillUsing = true;
        chargeStartTime = Time.time;
        chargeRoutine = player.StartCoroutine(Charge());
        player.ShakeCam(0.25f);
        player.anim.SetTrigger("Skill");
    }

    public override void OnSkillReleased()
    {
        if (!IsCharging) return;

        int level = GetChargeLevel();
        StopCharging();
        player.anim.SetInteger("chargingProcess", level);

        player.skillRangeCheck.processCheck(level);
        HitTargets(ChargeMultipliers[level]);
        player.skillRangeCheck.ClearTargets();
        player.skillRangeCheck.processCheck(0);

        player.isSkillUsing = false;
    }

    // 스킬 애니메이션이 끝났거나 차지 중에 죽었을 때
    public void EndSkill()
    {
        StopCharging();
        player.anim.SetFloat("chargingTime", 0);
        player.skillRangeCheck.processCheck(0);
    }

    private IEnumerator Charge()
    {
        player.skillRangeCheck.processCheck(1);
        player.anim.SetBool("isCharging", true);

        bool isFull = false;
        while (IsCharging)
        {
            player.anim.SetFloat("chargingTime", Time.time - chargeStartTime);

            if (!isFull && GetChargeLevel() == 2)
            {
                isFull = true;
                player.ShakeCam(1);
            }
            yield return null;
        }
    }

    private void StopCharging()
    {
        IsCharging = false;
        if (chargeRoutine != null)
        {
            player.StopCoroutine(chargeRoutine);
            chargeRoutine = null;
        }
        player.anim.SetBool("isCharging", false);
        player.StopShake();
        player.purpleEffect.SetActive(false);
    }

    private int GetChargeLevel()
    {
        float chargedTime = Time.time - chargeStartTime;
        if (chargedTime >= FullChargeTime) return 2;
        if (chargedTime >= FullChargeTime / 2) return 1;
        return 0;
    }

    private void HitTargets(float multiplier)
    {
        player.skillRangeCheck.ForEachTarget(target =>
        {
            if (multiplier > 0f)
                HitUtility.Hit(target, new DamageInfo(player.attackPower * multiplier, 20f, player.transform.position), player.smashHitEffect);
            else
                HitUtility.SpawnEffect(player.smashHitEffect, target.Position);
        });
    }
}