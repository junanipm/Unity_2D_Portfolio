public class WhiteMode : CombatMode
{
    public WhiteMode(PlayerCombat player) : base(player) {}

    public override float ComboWaitTime => 0.75f;
}
