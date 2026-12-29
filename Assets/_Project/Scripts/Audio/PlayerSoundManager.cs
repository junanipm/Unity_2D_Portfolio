using UnityEngine;

public class PlayerSoundManager : MonoBehaviour
{
    [Header("오디오1")]
    public AudioClip b_a1;
    public AudioClip b_a2;
    public AudioClip b_a3;
    public AudioClip b_s;
    public AudioClip p_a;
    public AudioClip p_s;
    public AudioClip y_a;
    public AudioClip y_s;
    [Header("오디오2")]
    public AudioClip dashClip;
    public AudioClip dieClip;
    
    public AudioClip jumpClip;

    void Play_B_A1()
    {
        SoundManager.Instance.SFXPlay(b_a1);
    }
    void Play_B_A2()
    {
        SoundManager.Instance.SFXPlay(b_a2);
    }
    void Play_B_A3()
    {
        SoundManager.Instance.SFXPlay(b_a3);
    }
    void Play_B_S()
    {
        SoundManager.Instance.SFXPlay(b_s);
    }
    void Play_P_A()
    {
        SoundManager.Instance.SFXPlay(p_a);
    }
    void Play_P_S()
    {
        SoundManager.Instance.SFXPlay(p_s);
    }
    void Play_Y_A()
    {
        SoundManager.Instance.SFXPlay(y_a);
    }
    void Play_Y_S()
    {
        SoundManager.Instance.SFXPlay(y_s);
    }
    void Play_Dash()
    {
        SoundManager.Instance.SFXPlay(dashClip);
    }
    void Play_Die()
    {
        SoundManager.Instance.SFXPlay(dieClip);
    }
    void Play_Jump()
    {
        SoundManager.Instance.SFXPlay(jumpClip);
    }
}
