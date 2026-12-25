
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Unity.VisualScripting;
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
        if (isTalking)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                NextTalk();
            }
        }
        else if (Input.GetKeyDown(KeyCode.F) && !isTalking && talkInt == 0 && npcType != 1 && playerIsInRange)
        {
            interUI.gameObject.SetActive(false);
            isTalking = true;
            playerController.Lock(MoveLock.Dialogue);
            if (npcCanvas != null)
            {
                npcCanvas.gameObject.SetActive(true);

            }

            StartTalk(talkDialogue);
            playerController.PlayerIdlePlay();
        }
    }

    protected void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isTalking && talkInt == 0)
        {
            if (npcType >= 1)
            {
                isTalking = true;
                playerController.Lock(MoveLock.Dialogue);
                if (npcCanvas != null)
                {
                    npcCanvas.gameObject.SetActive(true);

                }

                StartTalk(talkDialogue);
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

    public override void EndTalk()
    {
        talkNum = 0;
        npcCanvas.gameObject.SetActive(false);
        playerController.Unlock(MoveLock.Dialogue);
        isTalking = false;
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
                Debug.Log("포션");
            }




        }
        else if (npcType == 2)
        {
            uiManager.FadeOutStart();
            playerController.Lock(MoveLock.SceneMove);
            Invoke("LogoReveal", uiManager.fadeDuration + 1f);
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
        float elapsed = 0f;

        Color color = logoImage.color;
        color.a = 0f;
        logoImage.color = color;

        while (elapsed < 2)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / 2);

            color.a = alpha;
            logoImage.color = color;

            yield return null;
        }

        yield return Wait.Seconds(2f);
        GameManager.Instance.ResetGameStats();
        SceneManager.LoadScene("MainPage");
    }


}
