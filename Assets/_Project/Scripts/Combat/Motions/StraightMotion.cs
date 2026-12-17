using UnityEngine;

public sealed class StraightMotion : IProjectileMotion
{
    private readonly Vector2 direction;
    private readonly float speed;
    private readonly Space space;
    private float delay;

    public StraightMotion(Vector2 direction, float speed, float delay = 0f, Space space = Space.World)
    {
        this.direction = direction.normalized;
        this.speed = speed;
        this.delay = delay;
        this.space = space;
    }

    public void Tick(Transform t, float dt)
    {
        if(delay > 0f)
        {
            delay -= dt;
            return;
        }
        t.Translate(direction*speed*dt, space);
    }
}
