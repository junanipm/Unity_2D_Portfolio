using UnityEngine;

public class FinalBossAudio : MonoBehaviour
{
 
    public AudioClip a1;
    public AudioClip a2;
    public AudioClip hor;
    
    public AudioClip ham;
    public AudioClip arrow;
    public AudioClip dash;
    public AudioClip arrowrain;
    public AudioClip intro;
    public AudioClip landing;
    public AudioClip mapbreakdown;
    public AudioClip swordAura;
    

    // 애니메이션 이벤트와 보스 스크립트가 번호로 부른다
    public void SoundPlay(int sound)
    {
        AudioClip clip = sound switch
        {
            0 => a1,
            1 => a2,
            2 => hor,
            3 => swordAura,
            4 => ham,
            5 => arrow,
            6 => dash,
            7 => arrowrain,
            8 => intro,
            9 => landing,
            10 => mapbreakdown,
            _ => null
        };

        SoundManager.Instance.SFXPlay(clip);
    }
}
