public class YellowMode : CombatMode
{
    public YellowMode(PlayerCombat player) : base(player) {}

    protected override bool CanAttack => !player.isArrowLoading;

    public override void OnAttackReleased() => player.anim.ResetTrigger("Attack");
    public override void OnSkillPressed() => player.StartYellowSkill();
}
