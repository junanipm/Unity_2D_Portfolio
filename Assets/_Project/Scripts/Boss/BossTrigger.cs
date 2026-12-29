using Unity.Cinemachine;
using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    public CinemachineCamera cineCam;
    public BlueBoss blueBoss;
    public Transform bossArea;
    PlayerController playerController;
    [SerializeField]
    public GameObject bossWall;
    private bool hasPaused = false;
 

    
    void Awake()
    {
 
        playerController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        blueBoss = GameObject.FindGameObjectWithTag("Boss").GetComponent<BlueBoss>();
    }
    void Update()
    {
        PlayerPositionFounder();
        
    }
    void PlayerPositionFounder()
    {
        if(playerController.gameObject.transform.position.x >= -18f && !hasPaused)
        {
            hasPaused = true;
            cineCam.Follow = bossArea;
            blueBoss.BossStart();
            bossWall.SetActive(true);
            playerController.PlayerIdlePlay();
        }
    }
    public void BossClearCam()
    {
        cineCam.Follow = playerController.gameObject.transform;
        bossWall.SetActive(false);
    }
}
