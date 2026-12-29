
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PowerCrystyal : MonoBehaviour
{
    public GameObject clearEffect;
    
    public Image fadeImage;

    [Header("오디오")]
    public AudioClip colorClip;    

 
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SoundManager.Instance.SFXPlay(colorClip);
            GameObject clearEf = Instantiate(clearEffect, transform.position, transform.rotation);
            Destroy(clearEf, 2f);
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;
            StartCoroutine(Flash());
        }
    }

    // ── 자식이 바꿀 수 있는 부분 ──
    protected virtual Image FlashImage => fadeImage;
    protected virtual void OnFlashEnd() { }

    // 화면이 번쩍 덮였다가 서서히 걷힌다
    protected IEnumerator Flash()
    {
        yield return TimedEffect.Fade(FlashImage, 0f, 1f, 0.3f);
        yield return Wait.Seconds(1f);
        yield return TimedEffect.Fade(FlashImage, 1f, 0f, 2f);

        OnFlashEnd();
        FlashImage.gameObject.SetActive(false);
    }
}
