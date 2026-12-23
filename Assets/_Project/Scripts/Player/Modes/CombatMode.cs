public abstract class CombatMode
{
    protected readonly PlayerCombat player;
    protected readonly PlayerController controller;

    protected CombatMode(PlayerCombat player)
    {
        this.player = player;
        controller = player.GetComponent<PlayerController>();
    }

    public virtual float AttackMultiplier => 1f;
    public virtual PooledObject HitEffect => player.strikeEffect;
    public virtual bool HasSuperArmor => false;
    public virtual float ComboWaitTime => 0.6f;
    protected virtual bool CanAttack => !player.isAttackBuffered;

    public virtual void OnAttackPressed()
    {
        if (CanAttack) player.anim.SetTrigger("Attack");
    }

    public virtual void OnAttackReleased() { }
    public virtual void OnSkillPressed() { }
    public virtual void OnSkillReleased() { }
}