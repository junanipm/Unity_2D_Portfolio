using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
public class SoundManager : Singleton<SoundManager>
{

    public AudioMixer mixer;
    public AudioSource bgMusic;
    public AudioClip[] bgList;

    // 효과음 채널. 시작할 때 만들어 두고 계속 돌려 쓴다
    private const int SfxChannelCount = 32;
    private readonly AudioSource[] sfxChannels = new AudioSource[SfxChannelCount];
    private readonly float[] sfxStartTimes = new float[SfxChannelCount];

    public const string PREF_KEY_BG_VOLUME = "BG_Volume";
    public const string PREF_KEY_SFX_VOLUME = "SFX_Volume";
    protected override void OnInitialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        float bgVol = PlayerPrefs.GetFloat(PREF_KEY_BG_VOLUME, 1.0f);
        float sfxVol = PlayerPrefs.GetFloat(PREF_KEY_SFX_VOLUME, 1.0f);
        SetVolume("BG", bgVol);
        SetVolume("SFX", sfxVol);

        CreateSfxChannels();
    }

    protected override void OnRelease()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    public void PlayMusicByName(string clipName)
    {
        foreach (AudioClip clip in bgList)
        {
            if (clip.name != clipName) continue;

            BGSoundPlay(clip);
            return;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (AudioSource channel in sfxChannels) channel.Stop();   // 이전 씬의 효과음을 끊는다

        PlayMusicByName(scene.name);
    }

    public void BGVolume(float val)
    {
        SetVolume("BG", val);
    }
    public void SFXVolume(float val)
    {
        SetVolume("SFX", val);
    }

    private void SetVolume(string channel, float val)
    {

        val = Mathf.Clamp(val, 0.0f, 1.0f);


        float dbValue;
        if (val <= 0.0001f) 
        {
            dbValue = -80.0f;
        }
        else
        {
            dbValue = Mathf.Log10(val) * 20;
        }

        mixer.SetFloat(channel, dbValue);

        if (channel == "BG")
        {
            PlayerPrefs.SetFloat(PREF_KEY_BG_VOLUME, val);
        }
        else if (channel == "SFX")
        {
            PlayerPrefs.SetFloat(PREF_KEY_SFX_VOLUME, val);
        }
    }

    private void CreateSfxChannels()
    {
        AudioMixerGroup sfxGroup = mixer.FindMatchingGroups("SFX")[0];
        GameObject channelObject = new GameObject("SFX Channels");
        channelObject.transform.SetParent(transform);

        for (int i = 0; i < SfxChannelCount; i++)
        {
            AudioSource channel = channelObject.AddComponent<AudioSource>();
            channel.playOnAwake = false;
            channel.outputAudioMixerGroup = sfxGroup;
            channel.volume = 0.75f;
            sfxChannels[i] = channel;
        }
    }

    public void SFXPlay(string sfxName, AudioClip clip)
    {
        if (clip == null) return;

        int index = FindSfxChannel();
        sfxChannels[index].clip = clip;
        sfxChannels[index].Play();
        sfxStartTimes[index] = Time.unscaledTime;
    }

    // 쉬고 있는 채널을 찾고, 없으면 가장 먼저 시작한 채널을 고른다
    private int FindSfxChannel()
    {
        int oldest = 0;
        for (int i = 0; i < SfxChannelCount; i++)
        {
            if (!sfxChannels[i].isPlaying) return i;
            if (sfxStartTimes[i] < sfxStartTimes[oldest]) oldest = i;
        }
        return oldest;
    }

    public void BGSoundPlay(AudioClip clip)
    {
        if (bgMusic.clip == clip && bgMusic.isPlaying)
        {
            return;
        }

        bgMusic.outputAudioMixerGroup = mixer.FindMatchingGroups("BG")[0];
        bgMusic.clip = clip;
        bgMusic.loop = true;
        bgMusic.volume = 1.2f;
        bgMusic.Play();
    }
}
