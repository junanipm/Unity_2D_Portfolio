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

    // 스테이지에서는 GameManager와 같은 오브젝트에 붙어 있어 컴포넌트만 지운다
    protected override void RemoveDuplicate() => Destroy(this);

    protected override void OnInitialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        CreateSfxChannels();
    }

    // 믹서 볼륨은 Awake에서 바꾸면 적용되지 않을 수 있어 Start에서 불러온다
    private void Start()
    {
        BGVolume(PlayerPrefs.GetFloat(PREF_KEY_BG_VOLUME, 1.0f));
        SFXVolume(PlayerPrefs.GetFloat(PREF_KEY_SFX_VOLUME, 1.0f));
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
        SetVolume("BG", PREF_KEY_BG_VOLUME, val);
    }
    public void SFXVolume(float val)
    {
        SetVolume("SFX", PREF_KEY_SFX_VOLUME, val);
    }

    // 0~1 값을 데시벨로 바꿔 믹서에 넣고 저장한다
    private void SetVolume(string channel, string prefKey, float val)
    {
        val = Mathf.Clamp01(val);
        float dbValue = val <= 0.0001f ? -80.0f : Mathf.Log10(val) * 20;

        mixer.SetFloat(channel, dbValue);
        PlayerPrefs.SetFloat(prefKey, val);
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

    public void SFXPlay(AudioClip clip)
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
        bgMusic.volume = clip.name == "MainPage" ? 0.1f : 1f;   // 메인 화면 음악은 작게
        bgMusic.Play();
    }
}
