using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 대화가 끝나면 할 일. Inspector에서 여러 개를 고를 수 있다
[Flags]
public enum AfterTalk
{
    None = 0,
    ShowPotionToolTip = 1,
    UnlockPotion = 2,
    RefillAll = 4,
    Ending = 8
}

public class NPCText : TextChanger
{
    public Canvas npcCanvas;
    public GameObject interUI;
    public UIManager uiManager;
    public Image logoImage;

    [Header("대화 설정")]
    [SerializeField] private bool startOnTouch;   // 꺼져 있으면 F키로 말을 건다
    [SerializeField] private AfterTalk afterTalk;

    private bool playerIsInRange;
    private bool hasTalked;

    protected override void Awake()
    {
        base.Awake();
        uiManager = GameObject.Find("GameManager").GetComponent<UIManager>();
    }

    protected override void Start()
    {
        npcCanvas = GetComponentInChildren<Canvas>();
        interUI.SetActive(false);
        npcCanvas.gameObject.SetActive(false);
    }

    protected override void Update()
    {
        if (typer.IsPlaying)
        {
            typer.Update();
        }
        else if (playerIsInRange && !hasTalked && Time.timeScale > 0f && Input.GetKeyDown(KeyCode.F))
        {
            interUI.SetActive(false);
            BeginTalk();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") || typer.IsPlaying || hasTalked) return;

        if (startOnTouch)
        {
            BeginTalk();
            return;
        }

        interUI.SetActive(true);
        playerIsInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        interUI.SetActive(false);
        playerIsInRange = false;
    }

    private void BeginTalk()
    {
        playerController.Lock(MoveLock.Dialogue);
        npcCanvas.gameObject.SetActive(true);
        typer.Play(talkDialogue);
        playerController.PlayerIdlePlay();
    }

    protected override void EndTalk()
    {
        hasTalked = true;
        npcCanvas.gameObject.SetActive(false);
        playerController.Unlock(MoveLock.Dialogue);

        if (Has(AfterTalk.ShowPotionToolTip)) uiManager.ToolTipUIActive();
        if (Has(AfterTalk.UnlockPotion)) GameManager.Instance.Potions.Unlock();
        if (Has(AfterTalk.RefillAll))
        {
            GameManager.Instance.Potions.Refill();
            playerController.GetComponent<PlayerCombat>().RestoreAll();
        }
        if (Has(AfterTalk.Ending)) StartCoroutine(Ending());
    }

    private bool Has(AfterTalk action) => (afterTalk & action) != 0;

    // 화면이 어두워진 뒤 로고를 보여 주고 메인 화면으로 돌아간다
    private IEnumerator Ending()
    {
        playerController.Lock(MoveLock.SceneMove);
        uiManager.FadeOutStart();
        yield return Wait.Seconds(uiManager.fadeDuration + 1f);

        logoImage.gameObject.SetActive(true);
        yield return TimedEffect.Fade(logoImage, 0f, 1f, 2f);
        yield return Wait.Seconds(2f);

        GameManager.Instance.ResetGameStats();
        SceneManager.LoadScene("MainPage");
    }
}
