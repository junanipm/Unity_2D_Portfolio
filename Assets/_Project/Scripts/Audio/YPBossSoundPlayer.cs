using UnityEngine;

public class YPBossSoundPlayer : MonoBehaviour
{
    public AudioClip fire;
    public AudioClip crystal;
    public AudioClip change;
    public AudioClip meteor;
    public AudioClip sphere;
    public AudioClip spinespawn;

    public AudioClip spinefly;
    public AudioClip thunder;
    public AudioClip teleport;
    public AudioClip clear;

    // 애니메이션 이벤트와 보스 스크립트가 번호로 부른다
    public void SoundPlay(int sound)
    {
        AudioClip clip = sound switch
        {
            0 => fire,
            1 => crystal,
            2 => change,
            3 => meteor,
            4 => sphere,
            5 => spinespawn,
            6 => spinefly,
            7 => thunder,
            8 => teleport,
            9 => clear,
            _ => null
        };

        SoundManager.Instance.SFXPlay(clip);
    }
}
