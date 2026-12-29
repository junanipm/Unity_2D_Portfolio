using Unity.Cinemachine;
using UnityEngine;

public class BossTrigger : PlayerAreaTrigger
{
    public CinemachineCamera cineCam;
    public BlueBoss blueBoss;
    public Transform bossArea;
    public GameObject bossWall;

    protected override void Awake()
    {
        base.Awake();
        blueBoss = GameObject.FindGameObjectWithTag("Boss").GetComponent<BlueBoss>();
    }

    protected override void OnPlayerEnter()
    {
        cineCam.Follow = bossArea;
        blueBoss.BossStart();
        bossWall.SetActive(true);
        playerController.PlayerIdlePlay();
    }

    public void BossClearCam()
    {
        cineCam.Follow = playerController.gameObject.transform;
        bossWall.SetActive(false);
    }
}
