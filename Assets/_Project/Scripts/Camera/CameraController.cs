using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private CinemachineBasicMultiChannelPerlin noise;
    private Coroutine fading;

    void Awake()
    {
        noise = GetComponent<CinemachineBasicMultiChannelPerlin>();
    }

    public void ShakeCamera(float amplitude, float frequency)
    {
        StopFading();
        SetNoise(amplitude, frequency);
    }

    public void StopShake()
    {
        StopFading();
        SetNoise(0f, 0f);
    }

    public void SmoothStopShake(float fadeTime)
    {
        if (noise == null) return;

        StopFading();
        fading = StartCoroutine(FadeOutNoise(fadeTime));
    }

    // 줄어드는 중에 새 흔들기가 시작되면 이전 것을 멈춘다
    private void StopFading()
    {
        if (fading != null) StopCoroutine(fading);
        fading = null;
    }

    private void SetNoise(float amplitude, float frequency)
    {
        if (noise == null) return;

        noise.AmplitudeGain = amplitude;
        noise.FrequencyGain = frequency;
    }

    private IEnumerator FadeOutNoise(float duration)
    {
        float startAmp = noise.AmplitudeGain;
        float startFreq = noise.FrequencyGain;
        float timer = 0f;

        while (timer < duration)
        {
            float t = timer / duration;
            SetNoise(Mathf.Lerp(startAmp, 0f, t), Mathf.Lerp(startFreq, 0f, t));
            timer += Time.deltaTime;
            yield return null;
        }

        SetNoise(0f, 0f);
    }
}
