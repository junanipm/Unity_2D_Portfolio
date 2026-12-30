using UnityEngine;
using System.Collections;

using UnityEngine.UI;
using TMPro;

public class FinalBossTrigger : PlayerAreaTrigger
{
    public FinalBoss finalBoss;
    [SerializeField]
    public GameObject bossWall;
 
    public Animator wallAnim;
    public Animator pillarAnim;

    public CanvasGroup fadeGroup;
    public RectTransform topImage;
    public RectTransform bottomImage;
    public float openDuration = 1;

    public float fadeDuration = 1f;
    public AudioClip mapbreakdown;

    [Header("보스 다이얼로그")]
    public TextMeshProUGUI text;
    public TMP_Text inter;
    [Header("대사적는곳")]
    public string[] talkDialogue;

    public float backgroundDelay = 3f;

    private DialogueTyper typer;

    protected override void Awake()
    {
        base.Awake();
        typer = new DialogueTyper(text, EndTalk);
    }

    protected virtual void Start()
    {
        finalBoss = GameObject.Find("FinalBoss").GetComponent<FinalBoss>();
        
        playerController.Lock(MoveLock.Dialogue);
        typer.Play(talkDialogue);
    }

    protected override void Update()
    {
        base.Update();
        typer.Update();
    }

    protected override void OnPlayerEnter()
    {
        playerController.Lock(MoveLock.Cutscene);
        playerController.PlayerIdlePlay();
        finalBoss.BossStart();
        bossWall.SetActive(true);

        Invoke(nameof(BackgroundChanger), backgroundDelay);
    }

    void BackgroundChanger()
    {
        SoundManager.Instance.SFXPlay(mapbreakdown);
        wallAnim.enabled = true;
        pillarAnim.enabled = true;
    }

    void EndTalk()
    {
        StartCoroutine(EndTalkCoroutine());
    }

    IEnumerator EndTalkCoroutine()
    {
        if (fadeGroup == null)
        {
            Debug.LogError("CanvasGroup이 연결되지 않았습니다!");
            yield break; 
        }


        float duration = fadeDuration > 0f ? fadeDuration : 1f;
        yield return TimedEffect.Run(duration, t => fadeGroup.alpha = 1f - t, unscaled: true);

        text.gameObject.SetActive(false);
        inter.gameObject.SetActive(false);
        fadeGroup.gameObject.SetActive(false);

        yield return Wait.Seconds(1f);
        StartCoroutine(UIOpen());
    }

    IEnumerator UIOpen()
    {
        float targetY_Top = topImage.rect.height;
        float targetY_Bot = -bottomImage.rect.height;

        yield return TimedEffect.Run(openDuration, t =>
        {
            t = t * t * (3f - 2f * t);   // 천천히 시작해서 천천히 끝난다
            topImage.anchoredPosition = new Vector2(topImage.anchoredPosition.x, targetY_Top * t);
            bottomImage.anchoredPosition = new Vector2(bottomImage.anchoredPosition.x, targetY_Bot * t);
        });

        topImage.gameObject.SetActive(false);
        bottomImage.gameObject.SetActive(false);
        playerController.Unlock(MoveLock.Dialogue);
    }
}
