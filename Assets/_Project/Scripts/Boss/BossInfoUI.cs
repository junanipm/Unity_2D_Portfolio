using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 보스 이름이 서서히 나타났다가 사라지는 연출
public static class BossInfoUI
{
    private const float FadeTime = 2f;

    // 나타나기 → 잠깐 유지 → 사라지기
    public static IEnumerator Show(Image info, float holdTime)
    {
        yield return Appear(info, holdTime);
        yield return Disappear(info);
    }

    public static IEnumerator Appear(Image info, float holdTime)
    {
        info.gameObject.SetActive(true);
        yield return Fade(info, 0f, 1f);
        yield return Wait.Seconds(holdTime);
    }

    public static IEnumerator Disappear(Image info)
    {
        yield return Fade(info, 1f, 0f);
        info.gameObject.SetActive(false);
    }

    private static IEnumerator Fade(Image info, float from, float to)
    {
        Color color = info.color;
        float elapsed = 0f;

        while (elapsed < FadeTime)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(from, to, elapsed / FadeTime);
            info.color = color;
            yield return null;
        }
    }
}