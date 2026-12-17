using UnityEngine;

public sealed class HomingMotion : IProjectileMotion
{
    private readonly Transform target;
    private readonly float speed;
    private readonly float maxTurnDegPerSec;   // 0이면 제한 없음 (즉시 방향 전환)
    private Vector2 heading;

    public HomingMotion(Transform target, Vector2 startPosition, float speed, float maxTurnDegPerSec = 0f)
    {
        this.target = target;
        this.speed = speed;
        this.maxTurnDegPerSec = maxTurnDegPerSec;
        heading = target != null ? ((Vector2)target.position - startPosition).normalized : Vector2.zero;
    }

    public void Tick(Transform t, float dt)
    {
        if (target == null) return;

        Vector2 want = ((Vector2)(target.position - t.position)).normalized;

        if (maxTurnDegPerSec <= 0f)
        {
            heading = want;
        }
        else
        {
            float maxRad = maxTurnDegPerSec * Mathf.Deg2Rad * dt;
            heading = Vector3.RotateTowards(heading, want, maxRad, 0f);
        }

        t.position += (Vector3)(heading * speed * dt);
    }
}