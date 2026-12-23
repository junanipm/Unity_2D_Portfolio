public class BlueMode : CombatMode
{
    public BlueMode(PlayerCombat player) : base(player) {}

    public override void OnSkillPressed() => player.BlueSkill();
}
