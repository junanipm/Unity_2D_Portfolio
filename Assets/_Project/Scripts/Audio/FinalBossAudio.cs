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
    

    public void SoundPlay(int sound)
    {


        if (sound == 0)
        {
            SoundManager.Instance.SFXPlay("a1", a1);
        }
        else if (sound == 1)
        {
            SoundManager.Instance.SFXPlay("a2", a2);
        }
        else if (sound == 2)
        {
            SoundManager.Instance.SFXPlay("hor", hor);
        }
        else if (sound == 3)
        {
            SoundManager.Instance.SFXPlay("swordAura", swordAura);
        }
        else if (sound == 4)
        {
            SoundManager.Instance.SFXPlay("ham", ham);
        }
        else if (sound == 5)
        {
            SoundManager.Instance.SFXPlay("arrow", arrow);
        }
        else if (sound == 6)
        {
            SoundManager.Instance.SFXPlay("dash", dash);
        }
        else if (sound == 7)
        {
            SoundManager.Instance.SFXPlay("arrowrain", arrowrain);
        }
        else if (sound == 8)
        {
            SoundManager.Instance.SFXPlay("intro", intro);
        }
        else if (sound == 9)
        {
            SoundManager.Instance.SFXPlay("landing", landing);
        }
        else if (sound == 10)
        {
            SoundManager.Instance.SFXPlay("mapbreakdown", mapbreakdown);
        }




    }
}
