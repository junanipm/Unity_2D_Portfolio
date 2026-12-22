using System.Collections.Generic;
using UnityEngine;

public static class Wait
{
    private static readonly Dictionary<float, WaitForSeconds> cache = new Dictionary<float, WaitForSeconds>();

    public static WaitForSeconds Seconds(float seconds)
    {
        if (!cache.TryGetValue(seconds, out WaitForSeconds wait))
        {
            wait = new WaitForSeconds(seconds);
            cache[seconds] = wait;
        }
        return wait;
    }   
}
