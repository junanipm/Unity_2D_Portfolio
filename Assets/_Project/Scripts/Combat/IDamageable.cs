using UnityEngine;

public interface IDamageable
{
    bool IsAlive {get; }
    Vector3 Position {get; }
    void TakeDamage(in DamageInfo info);

}

public readonly struct DamageInfo
{
    public readonly float Amount;
    public readonly float Knockback;
    public readonly Vector2 SourcePosition;
    public DamageInfo(float amount, float knockback, Vector2 sourcePosition)
    {
        Amount = amount;
        Knockback = knockback;
        SourcePosition = sourcePosition;
    }
}

public static class DamageableExtensions
{
    public static  bool IsValidTarget(this IDamageable d) => d is UnityEngine.Object obj && obj != null && d.IsAlive;
}