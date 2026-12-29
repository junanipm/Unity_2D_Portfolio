using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class PortalBreakDown : MonoBehaviour
{
    public CinemachineCamera cineCam;
    private CameraController cameraController;
    PlayerController playerController;
    Animator anim;
    public AudioClip audioClip;
    [SerializeField]
    private float triggerX;
    bool hasPaused;
    public float amplitude;
    public float frequency;
    public float duration;
    void Awake()
    {
        anim = GetComponent<Animator>();
    }
    void Start()
    {
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();

        cameraController = cineCam.GetComponent<CameraController>();
        anim.enabled = false;
    }

    
    void Update()
    {
        PlayerPositionFounder();
    }
    void PlayerPositionFounder()
    {
        if (playerController.gameObject.transform.position.x >= -21f && !hasPaused)
        {

            hasPaused = true;
            playerController.Lock(MoveLock.Cutscene);
            playerController.PlayerIdlePlay();
            SoundManager.Instance.SFXPlay(audioClip);

            StartCoroutine(ShakeCamera());
        }
    }
    IEnumerator ShakeCamera()
    {
        cameraController.ShakeCamera(amplitude * 0.5f, frequency * 0.5f);
        yield return new WaitForSeconds(duration);
        anim.enabled = true;
        cameraController.ShakeCamera(amplitude, frequency);
        yield return new WaitForSeconds(duration);
        cameraController.SmoothStopShake(1f);
        yield return new WaitForSeconds(1f);
        playerController.Unlock(MoveLock.Cutscene);
    }
}
