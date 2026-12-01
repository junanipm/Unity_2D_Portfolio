using System;
using System.Collections;
using UnityEngine;

public interface IBossClearObserver
{
    void OnBossClear(int tern);
}

public class BackGroundColorChanger : MonoBehaviour, IBossClearObserver
{
 
    SpriteRenderer spriteRenderer;
    [SerializeField]
    public int count = 0;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OnBossClear(int tern)
    {
        if(tern == count)
            FadeInStart();
    }
    public void FadeInStart()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float elapsed = 0f;

        Color color = spriteRenderer.color;
        color.a = 0;
        spriteRenderer.color = color;

        while (elapsed < 2f)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / 2f);

            color.a = alpha;
            spriteRenderer.color = color;
            yield return null;

        }
        this.enabled = false;
    }

}
