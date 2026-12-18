using System;
using UnityEngine;

public class FallMotion : IProjectileMotion
{
    private readonly float speed;
    private readonly float landY;
    private readonly Action onLanded;
    private float delay;
    private bool landed;

    public FallMotion(float delay, float speed, float landY, Action onLanded)
    {
        this.delay = delay;
        this.speed = speed;
        this.landY = landY;
        this.onLanded = onLanded;
    }

     public void Tick(Transform t, float dt)
    {
        if (landed) return;
        if (delay > 0f)
        {
            delay -= dt;
            return;
        }

        Vector3 p = t.position;
        p.y -= speed * dt;

        if (p.y <= landY)
        {
            p.y = landY;
            landed = true;
            t.position = p;
            onLanded?.Invoke();
            return;
        }
        t.position = p;
    }
}
