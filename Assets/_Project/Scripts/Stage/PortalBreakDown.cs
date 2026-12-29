using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class PortalBreakDown : PlayerAreaTrigger
{
    public CinemachineCamera cineCam;
    private CameraController cameraController;
    Animator anim;
    public AudioClip audioClip;
    public float amplitude;
    public float frequency;
    public float duration;
    protected override void Awake()
    {
        base.Awake();
        anim = GetComponent<Animator>();
    }
    void Start()
    {
        cameraController = cineCam.GetComponent<CameraController>();
        anim.enabled = false;
    }

    protected override void OnPlayerEnter()
    {
        playerController.Lock(MoveLock.Cutscene);
        playerController.PlayerIdlePlay();
        SoundManager.Instance.SFXPlay(audioClip);

        StartCoroutine(ShakeCamera());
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
