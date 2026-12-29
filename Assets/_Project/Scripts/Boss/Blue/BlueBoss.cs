using UnityEngine;

public class BlueBoss : MonoBehaviour
{
    

    Animator anim;
    PlayerController playerController;
    CameraController cameraController;
    SpriteRenderer spriteRenderer;

    [SerializeField]
    private Material bossMat;
    [SerializeField]
    private Material bossOPMat;
    [SerializeField]
    private GameObject startEffect;
    public AudioClip change;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        cameraController = GameObject.Find("Virtual Camera").GetComponent<CameraController>();
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }
    void Start()
    {
        anim.enabled = false;
    }

    public void BossStart()
    {
        anim.enabled = true;
        anim.Play("Blue_Boss_OP");
    
        playerController.Lock(MoveLock.Cutscene);

    }
    void FirstShake()
    {
        cameraController.ShakeCamera(0.5f, 0.1f);
    }
    void SecondShake()
    {
        cameraController.ShakeCamera(1.5f, 0.25f);
    }
    void LastShake()
    {
        cameraController.ShakeCamera(5f, 0.25f);
    }
    void StopShake()
    {
        cameraController.StopShake();
    }
    void SmoothStop()
    {
        cameraController.SmoothStopShake(2f);
        
        anim.Play("Idle");
        spriteRenderer.material = bossMat;

    }
    void MatChange()
    {
        startEffect.SetActive(true);
        SoundManager.Instance.SFXPlay(change);
    }
    void BossClearMatchange()
    {
        spriteRenderer.material = bossOPMat;
    }

    public void PlayerPause(bool pause)
    {
        if (pause) playerController.Lock(MoveLock.Cutscene);
        else playerController.Unlock(MoveLock.Cutscene);
    }
    
}
