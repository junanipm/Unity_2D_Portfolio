using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{
    public Slider bgSlider;
    public Slider sfxSlider;

    void Start()
    {
        bgSlider.value = PlayerPrefs.GetFloat(SoundManager.PREF_KEY_BG_VOLUME, 1.0f);
        sfxSlider.value = PlayerPrefs.GetFloat(SoundManager.PREF_KEY_SFX_VOLUME, 1.0f);

        if (SoundManager.Instance == null)
        {
            Debug.LogError("SettingsMenu: SoundManager를 찾을 수 없습니다!");
            return;
        }

        bgSlider.onValueChanged.AddListener(SoundManager.Instance.BGVolume);
        sfxSlider.onValueChanged.AddListener(SoundManager.Instance.SFXVolume);
    }

    public void ResumeButton()
    {
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.isPaused)
            {
                GameManager.Instance.ResumeGame();
            }
        }

    }
    public void ExitButton()
    {
        Time.timeScale = 1f;
        GameManager.Instance.ResetGameStats();
        GameManager.Instance.isPaused = false;
        SceneManager.LoadScene("MainPage");
        
        
    }
}
