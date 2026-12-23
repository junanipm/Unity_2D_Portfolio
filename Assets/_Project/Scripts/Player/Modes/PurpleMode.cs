public class PurpleMode : CombatMode
{
    public PurpleMode(PlayerCombat player) : base(player) {}

    public override float AttackMultiplier => 3.5f;
    public override PooledObject HitEffect => player.smashHitEffect;
    public override bool HasSuperArmor => true;
    protected override bool CanAttack => !player.isAttacking;

    public override void OnSkillPressed() => player.PurpleSkill();
    public override void OnSkillReleased()
    {
        if(player.isCharging) player.OnPurpleSkillReleased();
    }
}
