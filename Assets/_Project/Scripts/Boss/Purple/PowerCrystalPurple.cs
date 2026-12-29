using UnityEngine;
using UnityEngine.UI;

public class PowerCrystalPurple : PowerCrystyal
{
    public Transform playerLocation;
    public float speed = 3;
    public  GameObject[] backGround;
    PurpleBoss purpleBoss;
    Image targetImage;
    bool isStoped;
    public AudioClip audioClip;
    void Start()
    {
        GameObject player = GameObject.Find("Player");
        GameObject fadeImage = GameObject.Find("PurpleImage");
        if (player != null)
        {
            playerLocation = player.transform;
        }
        targetImage = fadeImage.GetComponent<Image>();

        purpleBoss = GameObject.Find("PurpleBoss").GetComponent<PurpleBoss>();
        isStoped = true;


        Invoke(nameof(Stop), 1.1f);
        backGround[0] = GameObject.Find("3_BackGround_M");
        backGround[1] = GameObject.Find("3_BackGround_R");
        backGround[2] = GameObject.Find("3_BackGround_L");

    }
        
    void Update()
    {
        if (playerLocation != null && !isStoped)
        {

            float step = speed * Time.deltaTime;

            transform.position = Vector3.MoveTowards(transform.position, playerLocation.position, step);
        }
    }
    void Stop()
    {
        isStoped = false;
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameObject clearEf = Instantiate(clearEffect, transform.position, transform.rotation);
            SoundManager.Instance.SFXPlay(audioClip);
            Destroy(clearEf, 2f);
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;
            StartCoroutine(Flash());
        }
    }


    protected override Image FlashImage => targetImage;

    // 화면이 걷히면 배경을 바꾸고 보스 클리어 처리
    protected override void OnFlashEnd()
    {
        backGround[0].SetActive(true);
        backGround[1].SetActive(true);
        backGround[2].SetActive(true);
        
        purpleBoss.purpleBossClear();
    }
}
