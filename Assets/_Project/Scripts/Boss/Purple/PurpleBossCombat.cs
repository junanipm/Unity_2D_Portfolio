using UnityEngine;

using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
  
using Unity.VisualScripting;
using Unity.Mathematics;
using UnityEngine.Events;
using System.Linq;

public class PurpleBossCombat : YellowBossCombat
{
    PurpleBoss purpleBoss;
    [SerializeField]
    protected GameObject firePrecursor;
    [SerializeField]
    protected GameObject fire;
    [SerializeField]
    GameObject[] backGround;

    public GameObject powerCrystalPurple;
    bool bossCleared;
    protected override float SpineInterval => 0.3f;
    protected override float SpineMinDelay => 0.5f;
    protected override float SpineMaxDelay => 2f;

    protected override void Awake()
    {
        base.Awake();
        purpleBoss = GetComponent<PurpleBoss>();
    }

 
    protected override void Update() {}
    public override void StartBossFight()
    {
        if (patternCoroutine == null)
        {
            Debug.Log("보스전 시작 준비: 4초 후 패턴 시작");
            StartCoroutine(StartBossFightWithDelay(1f));
            bossHPSlider.gameObject.SetActive(true);
            bossLocation = 0;
            boxCollider.enabled = true;
 
        }
    }
    

    protected override void BossClear()
    {
        ClearAttacks();

        gameObject.layer = 11;
        boxCollider.enabled = false;
        StopAllCoroutines();
        bossCleared = true;
        StartCoroutine(ClearCoroutine(bossLocation));
    }
    protected IEnumerator ClearCoroutine(int location)
    {

        Vector3 startPosition = transform.position;
        Vector3 DieLocation;
        if (location == 0)
        {
            DieLocation = gameObject.transform.position + new Vector3(0, -3.5f, 0);
        }
        else
        {
            DieLocation = gameObject.transform.position + new Vector3(0, -5.5f, 0);
        }
        float duration = 2f;
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsedTime / duration);
            transform.position = Vector3.Lerp(startPosition, DieLocation, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = DieLocation;
        anim.SetTrigger("BossClear");
        yield return Wait.Seconds(1f);
        gameObject.layer = 11;
        bossHPSlider.gameObject.SetActive(false);
        GameObject crystal = Instantiate(powerCrystalPurple, transform.position, transform.rotation);
        purpleBoss.PlayerPause(true);
    }
    public override void ThunderStart()
    {
        base.ThunderStart();
        StartCoroutine(FireDelay());
    }
    protected IEnumerator FireDelay()
    {
        while (true)

        {
            float randomDelay = UnityEngine.Random.Range(10, 12);

            yield return new WaitForSeconds(randomDelay);
            FirePattern();
        }
    }
    protected void FirePattern()
    {
        StartCoroutine(FireInstantiate(playerPosition));
    }
    protected IEnumerator FireInstantiate(Vector3 playerposition)
    {
        Vector3 targetPosition = playerPosition + new Vector3(0, 1F, 0);
        GameObject firePrecursorObject = Instantiate(firePrecursor, targetPosition -new Vector3(0,2.0f,0), gameObject.transform.rotation);
        yield return Wait.Seconds(1f);
        Destroy(firePrecursorObject);
        GameObject fireObject = Instantiate(fire, targetPosition, gameObject.transform.rotation);
        soundPlayer.SoundPlay(0);
        Destroy(fireObject, 1f);
    }
    

    protected override void Meteor(int direction, Vector3 targetPosition)
    {
        base.Meteor(direction, targetPosition);
        StartCoroutine(MeteorSecond(direction));
    }

    IEnumerator MeteorSecond(int direction)
    {
        yield return Wait.Seconds(1f);
        base.Meteor(direction, target.position);
    }

}
