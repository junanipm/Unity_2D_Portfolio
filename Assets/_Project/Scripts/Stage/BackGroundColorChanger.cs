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
        Color color = spriteRenderer.color;

        yield return TimedEffect.Run(2f, t =>
        {
            color.a = t;
            spriteRenderer.color = color;
        });

        this.enabled = false;
    }

}
