using System;

[Flags]
public enum MoveLock
{
    None       = 0,
    Paused     = 1 << 0, 
    Dead       = 1 << 1,
    Attacking  = 1 << 2,
    Knockback  = 1 << 3,
    Dashing    = 1 << 4,
    Skill      = 1 << 5,
    Converting = 1 << 6 
}
