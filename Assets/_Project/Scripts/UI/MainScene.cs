using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainScene : MonoBehaviour
{
    public Image fadeImage;
    public float fadeDuration;
    private Coroutine fading;

    void Start()
    {
        fading = StartCoroutine(FadeIn());
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void GameStart()
    {
        StopCoroutine(fading);   // 밝아지는 중이었다면 멈춘다
        fadeImage.gameObject.SetActive(true);
        StartCoroutine(StartWithFadeOut());
    }

    public void GameExit()
    {
        Application.Quit();
    }

    public IEnumerator StartWithFadeOut()
    {
        yield return TimedEffect.Fade(fadeImage, 0f, 1f, fadeDuration);
        SceneManager.LoadScene("Stage00");
    }

    public IEnumerator FadeIn()
    {
        yield return TimedEffect.Fade(fadeImage, 1f, 0f, fadeDuration);
        fadeImage.gameObject.SetActive(false);
    }
}
