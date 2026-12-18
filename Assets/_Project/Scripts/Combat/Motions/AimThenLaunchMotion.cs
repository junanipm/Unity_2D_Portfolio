using UnityEngine;

public class AimThenLaunchMotion : IProjectileMotion
{
    private readonly Transform target;
    private readonly float aimDegPerSec;
    private readonly float launchSpeed;
    private readonly float spriteOffset;

    private bool isAiming;
    private bool isLaunched;
    private Vector2 launchDirection;

    public AimThenLaunchMotion(Transform target, float aimDegPerSec, float launchSpeed, float spriteOffset)
    {
        this.target = target;
        this.aimDegPerSec = aimDegPerSec;
        this.launchSpeed = launchSpeed;
        this.spriteOffset = spriteOffset;
    }

    public void StartAim() => isAiming = true;

    public void Launch(Transform t)
    {
        if (target != null)
        {
            launchDirection = ((Vector2)(target.position - t.position)).normalized;
            t.rotation = Quaternion.Euler(0f, 0f, AngleOf(launchDirection) + spriteOffset);
        }
        isLaunched = true;
    }

    public void Tick(Transform t, float dt)
    {
        if (isLaunched)
        {
            t.position += (Vector3)(launchDirection * launchSpeed * dt);
            return;
        }
        if (!isAiming || target == null) return;

        Vector2 toTarget = target.position - t.position;
        float wantAngle = AngleOf(toTarget) + spriteOffset;
        float z = Mathf.MoveTowardsAngle(t.eulerAngles.z, wantAngle, aimDegPerSec * dt);
        t.rotation = Quaternion.Euler(0f, 0f, z);
    }

    private static float AngleOf(Vector2 v) => Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
}
