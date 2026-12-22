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

    public void SoundPlay(int sound)
    {


        if (sound == 0)
        {
            SoundManager.Instance.SFXPlay("fire", fire);
        }
        else if (sound == 1)
        {
            SoundManager.Instance.SFXPlay("crystal", crystal);
        }
        else if (sound == 2)
        {
            SoundManager.Instance.SFXPlay("change", change);
        }
        else if (sound == 3)
        {
            SoundManager.Instance.SFXPlay("meteor", meteor);
        }
        else if (sound == 4)
        {
            SoundManager.Instance.SFXPlay("sphere", sphere);
        }
        else if (sound == 5)
        {
            SoundManager.Instance.SFXPlay("spinespawn", spinespawn);
        }
        else if (sound == 6)
        {
            SoundManager.Instance.SFXPlay("spinefly", spinefly);
        }
        else if (sound == 7)
        {
            SoundManager.Instance.SFXPlay("thunder", thunder);
        }
        else if (sound == 8)
        {
            SoundManager.Instance.SFXPlay("teleport", teleport);
        }
        else if (sound == 9)
        {
            SoundManager.Instance.SFXPlay("clear", clear);
        }



    }
}
