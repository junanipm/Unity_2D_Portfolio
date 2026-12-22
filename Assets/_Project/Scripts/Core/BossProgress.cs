using System;

public enum BossID
{
    firstBoss = 1,
    secondBoss = 2,
    thirdBoss = 3
}
[Flags]
public enum BossFlags
{
    None = 0,
    First = 1 << 0,
    Second = 1 << 1,
    Third = 1 << 2
}

public class BossProgress
{
    public BossFlags Cleared { get; private set;}
    
    public int ClearedCount
    {
        get
        {
            int count = 0;
            for(int bits = (int)Cleared; bits != 0; bits &= bits -1) count++;
            return count;
        }
    }

    public bool IsCleared(BossID id) => (Cleared & ToFlag(id)) != 0;

    public bool Clear(BossID id)
    {
        if(IsCleared(id)) return false;
        Cleared |= ToFlag(id);
        return true;
    }

    public void Reset() => Cleared = BossFlags.None;

    private static BossFlags ToFlag(BossID id) => (BossFlags)(1 << (int)id -1);
}