using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 정해진 시간 동안 값을 서서히 바꾸는 연출
public static class TimedEffect
{
    // duration초 동안 진행도 0~1을 매 프레임 step에 넘긴다. 마지막에는 항상 1을 넘긴다
    public static IEnumerator Run(float duration, Action<float> step, bool unscaled = false)
    {
        if (duration <= 0f) step(1f);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += unscaled ? Time.unscaledDeltaTime : Time.deltaTime;
            step(Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
    }

    // 이미지의 투명도를 from에서 to로 바꾼다
    public static IEnumerator Fade(Image image, float from, float to, float duration)
    {
        Color color = image.color;

        return Run(duration, t =>
        {
            color.a = Mathf.Lerp(from, to, t);
            image.color = color;
        });
    }
}
