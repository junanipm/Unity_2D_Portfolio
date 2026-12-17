using UnityEngine;

public static class TransformExtensions
{
    public static void FaceX(this Transform t, float dirX, bool spriteFaceRight = true)
    {
        Vector3 s = t.localScale;
        bool wantRight = dirX >= 0f;
        s.x = Mathf.Abs(s.x) * (wantRight == spriteFaceRight ? 1f : -1f);
        t.localScale = s; 
    }
}
