using UnityEngine;

public class YellowBossTrigger : PlayerAreaTrigger
{
    public YellowBoss yellowBoss;
    public GameObject bossWall;

    private void Start()
    {
        yellowBoss = GameObject.Find("YellowBoss").GetComponent<YellowBoss>();
    }

    protected override void OnPlayerEnter()
    {
        yellowBoss.BossStart();
        bossWall.SetActive(true);
        playerController.PlayerIdlePlay();
    }
}
