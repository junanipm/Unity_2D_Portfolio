
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
public class NPCText : TextChanger
{
    public Canvas npcCanvas;
    public GameObject interUI;
    public UIManager uiManager;
    protected int talkInt;
    public int npcType;
    private bool playerIsInRange = false;
    public Image logoImage;
    

   
    protected override void Awake()
    {
        base.Awake();
        uiManager = GameObject.Find("GameManager").GetComponent<UIManager>();
    }
    protected override void Start()
    {

        npcCanvas = GetComponentInChildren<Canvas>();
        interUI.gameObject.SetActive(false);
        npcCanvas.gameObject.SetActive(false);
        
        
    }
    protected override void Update()
    {
        if (typer.IsPlaying)
        {
            typer.Update();
        }
        else if (Input.GetKeyDown(KeyCode.F) && talkInt == 0 && npcType != 1 && playerIsInRange)
        {
            interUI.gameObject.SetActive(false);
            playerController.Lock(MoveLock.Dialogue);
            if (npcCanvas != null)
            {
                npcCanvas.gameObject.SetActive(true);

            }

            typer.Play(talkDialogue);
            playerController.PlayerIdlePlay();
        }
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !typer.IsPlaying && talkInt == 0)
        {
            if (npcType >= 1)
            {
                playerController.Lock(MoveLock.Dialogue);
                if (npcCanvas != null)
                {
                    npcCanvas.gameObject.SetActive(true);

                }

                typer.Play(talkDialogue);
                playerController.PlayerIdlePlay();
            }
            else
            {
                interUI.gameObject.SetActive(true);
                playerIsInRange = true;

            }
        }

    }

    protected void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            interUI.gameObject.SetActive(false);
            playerIsInRange = false;
        }
    }

    protected override void EndTalk()
    {
        npcCanvas.gameObject.SetActive(false);
        playerController.Unlock(MoveLock.Dialogue);
        talkInt++;
        if (npcType == 1)
        {

            Scene currentScene;
            currentScene = SceneManager.GetActiveScene();
            string sceneName = currentScene.name;
            if (sceneName == "Stage02" || sceneName == "Stage05")
            {
                if (sceneName == "Stage02")
                {
                    uiManager.ToolTipUIActive();
                }


                GameManager.Instance.Potions.Unlock(); 

            }
            else if (sceneName == "Stage08")
            {
                GameManager.Instance.Potions.Refill();
                PlayerCombat playerCombat = playerController.gameObject.GetComponent<PlayerCombat>();
                playerCombat.RestoreAll();
            }




        }
        else if (npcType == 2)
        {
            uiManager.FadeOutStart();
            playerController.Lock(MoveLock.SceneMove);
            Invoke(nameof(LogoReveal), uiManager.fadeDuration + 1f);
        }
    }
    void LogoReveal()
    {
        if (logoImage != null)
        {
            StartCoroutine(MainLogoReveal());
        }
        else return;
    }
    IEnumerator MainLogoReveal()
    {
        logoImage.gameObject.SetActive(true);
        yield return TimedEffect.Fade(logoImage, 0f, 1f, 2f);

        yield return Wait.Seconds(2f);
        GameManager.Instance.ResetGameStats();
        SceneManager.LoadScene("MainPage");
    }


}
