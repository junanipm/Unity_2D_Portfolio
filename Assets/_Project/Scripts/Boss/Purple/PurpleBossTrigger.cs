using UnityEngine;

public class PurpleBossTrigger : PlayerAreaTrigger
{
    public PurpleBoss purpleBoss;
    public GameObject bossWall;

    private void Start()
    {
        purpleBoss = GameObject.Find("PurpleBoss").GetComponent<PurpleBoss>();
    }

    protected override void OnPlayerEnter()
    {
        purpleBoss.BossRevival();
        bossWall.SetActive(true);
        playerController.PlayerIdlePlay();
    }
}
