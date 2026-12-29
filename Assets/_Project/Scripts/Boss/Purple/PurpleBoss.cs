using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;
  
using UnityEngine.UI;
public class PurpleBoss : YellowBoss
{
 
    public RuntimeAnimatorController opAnim;
    public RuntimeAnimatorController basicAnim;
    public GameObject transitionObject;
    public GameObject y_Tile;
    public GameObject y_Col;
    public GameObject p_Tile;
    public GameObject p_Col;

    public GameObject bossWall;

    public GameObject powerCrystalYellow;
    UIManager uiManager;
    
    protected AnimatorConverter animatorConverter;

    [SerializeField]
    protected Image bossInfo;

    protected YPBossSoundPlayer soundPlayer;
    protected override void Awake()
    {
        base.Awake();
        uiManager = GameObject.Find("GameManager").GetComponent<UIManager>();
        anim.runtimeAnimatorController = opAnim;
    }
    protected override void Start()
    {
        soundPlayer = GetComponent<YPBossSoundPlayer>();
        originalOrthoSize = 5.5f;
        Invoke(nameof(BossStart), 1.5f);
        bossCamera.Follow = gameObject.transform;
        cineCam.Priority = 0;
        bossCamera.Priority = 1;
        animatorConverter = GameObject.Find("Player").GetComponent<AnimatorConverter>();
        playerController.Lock(MoveLock.Cutscene);
        cineCamConfiner.BoundingShape2D = bossMap;
        uiManager.FadeInStart();
    }

    public void PlayerPause(bool pause)
    {
        if (pause) playerController.Lock(MoveLock.Cutscene);
        else playerController.Unlock(MoveLock.Cutscene);
    }
    public override void BossStart()
    {

        anim.enabled = true;
        anim.Play("Y_Boss_Die");
        cineCam.Priority = 1;
        bossCamera.Priority = 0;

        StartCoroutine(YellowUnlock());


    }

    IEnumerator YellowUnlock()
    {
        anim.SetTrigger("Clear");
        powerCrystalYellow.SetActive(true);

        yield return Wait.Seconds(7.05f);

        GameManager.Instance.ClearBoss(BossID.secondBoss, 0);

        playerController.Unlock(MoveLock.Cutscene);
        uiManager.ToolTipUIActive();
    }

    public void BossRevival()
    {
        playerController.Lock(MoveLock.Cutscene);
        anim.Play("P_Boss_Revival");


    }
    public void AnimatorChange()
    {
        string hexCode = "#F060FF";
        Color emiColor;
        soundPlayer.SoundPlay(2);
        GameObject transition = Instantiate(transitionObject, new Vector3(14, 0, 0), quaternion.identity);
        Destroy(transition, 1f);
        y_Col.SetActive(false);
        y_Tile.SetActive(false);
        p_Col.SetActive(true);
        p_Tile.SetActive(true);

        

        if (ColorUtility.TryParseHtmlString(hexCode, out emiColor))
        {
            spriteRenderer.material.SetColor("_Color", emiColor);
        }
        spriteRenderer.material.SetFloat("EmissionPower", 1.5f);

        anim.runtimeAnimatorController = basicAnim;
        gameObject.transform.position = new Vector3(14, 0, 0);
        BossIntro();
        Invoke(nameof(BossEntry), 3f);
    }

    public void BossIntro()
    {
        StartCoroutine(BossInfoUI.Show(bossInfo, 1f));
    }


    public override void BossEntry()
    {
        playerController.Unlock(MoveLock.Cutscene);
        anim.Play("Idle");

        BossTP();
    }

    public void purpleBossClear()
    {
        bossWall.SetActive(false);
        cineCam.Priority = 1;
        bossCamera.Priority = 0;
        cineCam.Lens.OrthographicSize = originalOrthoSize;
        cineCam.Follow = playerController.gameObject.transform;
        cineCamConfiner.BoundingShape2D = originalMap;
        PlayerPause(false);
        purpleUnlock();
        
    }
    public void purpleUnlock()
    {
        GameManager.Instance.ClearBoss(BossID.thirdBoss, 1);
    }
}
