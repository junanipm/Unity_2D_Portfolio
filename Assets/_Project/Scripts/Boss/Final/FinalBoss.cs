using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using UnityEngine.UI;


public class FinalBoss : MonoBehaviour
{
 

    protected Animator anim;
    protected PlayerController playerController;
    protected SpriteRenderer spriteRenderer;

    public FinalBossTrigger finalBossTrigger;
    public CinemachineCamera cineCam;
    protected CinemachineConfiner2D cineCamConfiner;
    public CinemachineCamera bossCamera;
    protected FinalBossCombat finalBossCombat;

    public PolygonCollider2D originalMap;
    public PolygonCollider2D bossMap;
    protected Transform cameraLock;
    protected float originalOrthoSize;

    public GameObject animWallBefore;
    public GameObject animWallAfter;

    public GameObject bossOPParticle;

    public Image bossInfo;

    FinalBossAudio finalBossAudio;
    protected void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        finalBossTrigger = GameObject.Find("BossTrigger").GetComponent<FinalBossTrigger>();
        cineCam = GameObject.Find("Virtual Camera").GetComponent<CinemachineCamera>();
        cineCamConfiner = GameObject.Find("Virtual Camera").GetComponent<CinemachineConfiner2D>();
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        finalBossCombat = GetComponent<FinalBossCombat>();

        finalBossAudio = GetComponent<FinalBossAudio>();
    }
    protected void Start()
    {
        originalOrthoSize = cineCam.Lens.OrthographicSize;

    }


    void Update()
    {

    }
    public void BossStart()
    {
        cineCam.Priority = 0;
        bossCamera.Priority = 1;
        StartCoroutine(BossStartCoroutine());
    }
    protected virtual IEnumerator BossStartCoroutine()
    {
        yield return Wait.Seconds(1);

        finalBossAudio.SoundPlay(8);
        GameObject bossOP = Instantiate(bossOPParticle, new Vector3(10, -1.4f, 0), Quaternion.identity);
        Destroy(bossOP, 2f);
        yield return Wait.Seconds(0.5f);
        gameObject.transform.position = new Vector3(10, -3f, 0);
        anim.SetTrigger("OP");
        
        yield return Wait.Seconds(1f);
        StartCoroutine(BossInfoUI.Show(bossInfo, 2f));
        yield return Wait.Seconds(1f);
        anim.SetTrigger("Teleport");
        playerController.Unlock(MoveLock.Cutscene);
        
        yield return Wait.Seconds(0.3f);
        gameObject.transform.position = new Vector3(10, 20f, 0);
        animWallAfter.SetActive(true);
        yield return Wait.Seconds(0.66f);
        animWallBefore.SetActive(false);
        yield return Wait.Seconds(1.34f);
        animWallAfter.SetActive(false);
        yield return Wait.Seconds(1f);
        finalBossCombat.FinalBossCombatStart();
    }
    
}
