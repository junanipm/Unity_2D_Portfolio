using UnityEngine;
using Unity.Cinemachine;
using Unity.Mathematics;
using System.Collections;

using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.Rendering;

public class FinalBossTrigger : PlayerAreaTrigger
{
    public FinalBoss finalBoss;
    protected PlayerCombat playerCombat;
    [SerializeField]
    public GameObject bossWall;
 
    public Animator wallAnim;
    public Animator pillarAnim;


    
    SpriteRenderer wallSpriteRenderer;
 

    public CanvasGroup fadeGroup;
    public RectTransform topImage;
    public RectTransform bottomImage;
    public float openDuration = 1;

    public float fadeDuration = 1f;
    public AudioClip mapbreakdown;

    [Header("보스 다이얼로그")]
    public TMP_Text dialogueText;
    public TextMeshProUGUI text;
    public string[] dialogues;
    protected bool isTalking;
    public TMP_Text inter;
    public int talkNum;
    [Header("대사적는곳")]
    public string[] talkDialogue;

    public float backgroundDelay = 3f;
    protected virtual void Start()
    {

        finalBoss = GameObject.Find("FinalBoss").GetComponent<FinalBoss>();
        
        playerController.Lock(MoveLock.Dialogue);
        isTalking = true;
        StartTalk(talkDialogue);
    }

    protected override void Update()
    {
        base.Update();

        if (isTalking)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                NextTalk();
            }
        }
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

    protected void StartTalk(string[] talks)
    {
        dialogues = talks;

        StartCoroutine(Typing(dialogues[talkNum]));
        isTalking = true;
    }

    protected void NextTalk()
    {
        dialogueText.text = null;

        talkNum++;
        if (talkNum == dialogues.Length)
        {
            EndTalk();
            return;
        }
        StartCoroutine(Typing(dialogues[talkNum]));
    }

    public virtual void EndTalk()
    {
        talkNum = 0;

        
        
        isTalking = false;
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

        dialogueText.gameObject.SetActive(false);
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

    public static void TMPDOText(TextMeshProUGUI text, float duration)
    {
        text.maxVisibleCharacters = 0;
        DOTween.To(x => text.maxVisibleCharacters = (int)x, 0f, text.text.Length, duration);

    }
    protected IEnumerator Typing(string talk)
    {


        if (talk.Contains("  ")) talk = talk.Replace("  ", "\n");
        text.text = talk;
        TMPDOText(text, 1);

        yield return Wait.Seconds(1.5f);
        
    }
    

}
