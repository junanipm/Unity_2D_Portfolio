using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangeCheck : MonoBehaviour
{
    protected BoxCollider2D boxCollider2D;
    protected virtual void Awake()
    {
        boxCollider2D = GetComponent<BoxCollider2D>();
    }
    

    protected readonly HashSet<IDamageable> targets = new HashSet<IDamageable>();
    private readonly List<IDamageable> iterationBuffer  = new List<IDamageable>();

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        AddTarget(other);
    }
    protected virtual void OnTriggerExit2D(Collider2D other)
    {
        RemoveTarget(other);
    }


    public void SetArea(Vector2 size, Vector2 offset)
    {
        boxCollider2D.size = size;
        boxCollider2D.offset = offset;
    }

    protected void AddTarget(Collider2D other)
    {
        if (other.TryGetComponent(out IDamageable target))
        {
            targets.Add(target);
        }
    }

    protected void RemoveTarget(Collider2D other)
    {
        if (other.TryGetComponent(out IDamageable target))
        {
            targets.Remove(target);
        }
    }

    public bool HasTarget => targets.Count >0;

    public void ForEachTarget(System.Action<IDamageable> action)
    {
        iterationBuffer.Clear();
        iterationBuffer.AddRange(targets);
        foreach(var t in iterationBuffer)
        {
            if(!t.IsValidTarget())
            {
                targets.Remove(t);
                continue;
            }
            action(t);
        }
    }
    public void ClearTargets() => targets.Clear();
}
