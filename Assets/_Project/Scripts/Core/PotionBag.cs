using System;

// 포션 개수와 규칙. 화면에 그리는 일은 UIManager가 한다
public class PotionBag
{
    public int Max { get; private set; }
    public int Count { get; private set; }

    public event Action Changed;

    // 최대 개수가 0 → 1 → 3으로 늘고 가득 찬다
    public void Unlock()
    {
        if (Max == 0) Max = 1;
        else if (Max == 1) Max = 3;
        else return;

        Refill();
    }

    public void Refill()
    {
        Count = Max;
        Changed?.Invoke();
    }

    // 있으면 하나 쓰고 true, 없으면 false
    public bool TryUse()
    {
        if (Count <= 0) return false;

        Count--;
        Changed?.Invoke();
        return true;
    }

    public void Reset()
    {
        Max = 0;
        Refill();
    }
}