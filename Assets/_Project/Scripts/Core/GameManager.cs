using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;
using UnityEngine.UI;


public class GameManager : Singleton<GameManager>
{

    public BossProgress Bosses { get; } = new BossProgress();

    public bool isPaused;
    public bool isToolTipOn;
    public GameObject menuUI;

    public PlayerState savedState = PlayerState.Blue; 

    public PotionBag Potions { get; } = new PotionBag();

    public float playerInstanceMaxHP;
    public float playerInstanceMaxST;
    public float playerInstanceCurrentHP;
    public float playerInstanceCurrentST;

    public float playerInstanceAttackPower;
    bool isLoading;
    
    Scene currentScene;
    public float fadeDuration;
    public Image fadeImage;
    public GameObject manualSet;
    protected override void OnInitialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        savedState = PlayerState.Blue;

        playerInstanceCurrentHP = 100;
        playerInstanceCurrentST = 100;
        menuUI = GameObject.Find("Settings");
        Transform manualSetTransform = menuUI.transform.Find("ManualSet");
        manualSet = manualSetTransform.gameObject;
        UIManager uiManager = GameObject.Find("GameManager").GetComponent<UIManager>();

        currentScene = SceneManager.GetActiveScene();
        fadeDuration = uiManager.fadeDuration;
        QualitySettings.vSyncCount = 0; 
        Application.targetFrameRate = 120;
        ResetGameStats();
    }
    protected override void OnRelease()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isToolTipOn && menuUI != null)
        {

            if (isPaused)
            {
                manualSet.gameObject.SetActive(false);
                ResumeGame();
            }
            else
            {
                PauseGame();
 
            }
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLoading = false;

        currentScene = SceneManager.GetActiveScene();
        string sceneName = currentScene.name;


        GameObject player = GameObject.Find("Player");
        if (player == null) return;   // 메인 화면에는 플레이어가 없다

        PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();

        menuUI = GameObject.Find("Settings");
        Transform manualSetTransform = menuUI.transform.Find("ManualSet");
        manualSet = manualSetTransform.gameObject;

        if (menuUI != null && !isPaused)
        {
            menuUI.gameObject.SetActive(false);
        }
        
        if (manualSet != null & !isPaused)
        {
            manualSet.gameObject.SetActive(false);
        }

        playerCombat.LoadStats(playerInstanceMaxHP, playerInstanceMaxST,
            playerInstanceCurrentHP, playerInstanceCurrentST, playerInstanceAttackPower);

        if (fadeImage == null)
        {
            fadeImage = GameObject.Find("Fade").GetComponent<Image>();

            if (fadeImage == null)
            {
                Debug.LogError("FadePanel을 찾을 수 없습니다!");

            }
        }

        StartCoroutine(FadeIn());
    }
    public void ResumeGame()
    {

        menuUI.SetActive(false); 
        
        Time.timeScale = 1f;          
        isPaused = false;

        if (manualSet.activeInHierarchy)
        {
            manualSet.gameObject.SetActive(false);
        }
            Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    public void PauseGame()
    {

        menuUI.SetActive(true);  
        Time.timeScale = 0f;          
        isPaused = true;
        
   
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void SavePlayerState(PlayerState state)
    {
        savedState = state;
    }

    public PlayerState LoadPlayerState()
    {
        return savedState;
    }
    public void SavePlayer()
    {
        PlayerCombat player = GameObject.Find("Player").GetComponent<PlayerCombat>();
        if (player.currentHP <= 0) return;

        playerInstanceMaxHP = player.playerMaxHP;
        playerInstanceMaxST = player.playerMaxST;
        playerInstanceCurrentHP = player.currentHP;
        playerInstanceCurrentST = player.currentST;
        playerInstanceAttackPower = player.attackPower;
    }

    // 저장하고 씬 이동
    public void MoveScene(string sceneName)
    {
        if (isLoading) return;
        isLoading = true;

        SavePlayer();
        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator FadeIn()
    {
        fadeDuration = 1.5f;
        Color fadeColor = fadeImage.color;
        fadeColor.a = 1f;
        fadeImage.color = fadeColor;
        fadeImage.gameObject.SetActive(true);
        fadeColor.a = 1f;

        float elapsedTime = 0f;


        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;

            float newAlpha = 1.0f - (elapsedTime / fadeDuration); 
            fadeColor.a = newAlpha;
            fadeImage.color = fadeColor;
            yield return null; 
        }


        fadeColor.a = 0f;
        fadeImage.color = fadeColor;
    }
    
    public void ResetGameStats()
    {
        Debug.Log("GameManager 데이터를 초기화합니다.");


        savedState = PlayerState.White; 
        playerInstanceCurrentHP = 100;
        playerInstanceCurrentST = 100;
        playerInstanceMaxHP = 100; 
        playerInstanceMaxST = 100;
        playerInstanceAttackPower = 10;

        Potions.Reset();

        Bosses.Reset();
    }
    public void ClearBoss(BossID id, int backgroundIndex = -1)
    {
        // 처음 잡았을 때만 보상
        if (Bosses.Clear(id))
        {
            GiveBossReward(id);
            GameObject.Find("GameManager").GetComponent<UIManager>().DecoUIActivate();
            FindFirstObjectByType<AnimatorConverter>().UnlockState((int)id);
            SavePlayer();
        }

        // 배경 변경 알림
        var observers = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                            .OfType<IBossClearObserver>();
        foreach (var observer in observers)
            observer.OnBossClear(backgroundIndex);
    }

    
    // 새 색이 해금되면 능력치가 오르고 체력과 스태미나가 가득 찬다
    private void GiveBossReward(BossID id)
    {
        PlayerCombat player = GameObject.Find("Player").GetComponent<PlayerCombat>();

        switch (id)
        {
            case BossID.firstBoss:
                player.SetStats(200, 150, 20);
                break;
            case BossID.secondBoss:
                player.SetStats(300, 200, 25);
                break;
            case BossID.thirdBoss:
                player.SetStats(player.playerMaxHP, player.playerMaxST, 30);
                break;
        }

        player.RestoreAll();
    }
}
