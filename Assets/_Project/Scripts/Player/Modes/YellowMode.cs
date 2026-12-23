using System.Collections;
using UnityEngine;

public class YellowMode : CombatMode
{
    private const float ReloadTime = 0.6f;
    private const float RainDistance = 7f;
    private const float RainHeight = 2f;

    private bool isArrowLoading;
    private float skillDirection;

    public YellowMode(PlayerCombat player) : base(player) { }

    protected override bool CanAttack => !isArrowLoading;

    public override void OnAttackReleased() => player.anim.ResetTrigger("Attack");

    // 활 쏘는 애니메이션만 시작한다. 화살비는 애니메이션 중간에 떨어진다
    public override void OnSkillPressed()
    {
        if (!player.CanUseSkill(PlayerState.Yellow)) return;

        skillDirection = controller.lastMoveDirc;
        player.anim.SetTrigger("Skill");
        player.y_SkillAnimObject.SetActive(true);
    }

    public void ShootArrow()
    {
        Projectile arrow = PoolManager.Spawn(player.arrowPrefab, player.firePoint.position, player.transform.rotation);
        arrow.Init(player.attackPower, controller.lastMoveDirc * player.firePoint.right);
        player.StartCoroutine(Reload());
    }

    public void LaunchArrowRain()
    {
        if (!player.TryUseSkill(PlayerState.Yellow)) return;

        Vector3 position = player.transform.position;
        Vector2 launchPoint = new Vector2(position.x + skillDirection * RainDistance, position.y + RainHeight);

        SoundManager.Instance.SFXPlay("Y_s", player.y_s);
        GameObject arrowRain = Object.Instantiate(player.y_SkillPrefab, launchPoint, player.transform.rotation);
        arrowRain.GetComponent<YellowSkill>().Init(player.attackPower, 0.15f);
    }

    private IEnumerator Reload()
    {
        isArrowLoading = true;
        yield return Wait.Seconds(ReloadTime);
        isArrowLoading = false;
    }
}