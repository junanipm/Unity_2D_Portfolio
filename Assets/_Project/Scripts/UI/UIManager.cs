using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class UIManager : MonoBehaviour
{

    public Transform canvasTransform;
    PlayerCombat playerCombat;
    public Slider hpSlider;
    public Slider stSlider;
    public Image stFillImage;
    public Image cooldownImage;
    public SkillCoolManager skillCoolManager;
    public PlayerState currentState { get; private set; }
    private Vector2 skillIconPosition;
    public bool isFadeIn;
    public bool isFadeOut;
    public Image fadeImage;
    public float fadeDuration = 1.5f;

    [Header("모드 아이콘")]
    public Image currentIcon;
    public Image leftIcon;
    public Image rightIcon;
    public Image skillIcon;
    public Image stateFrame;
    public Image skillFrame;

    public Sprite lockedIcon;



    [Header("포션")]
    public int potionCurrent;
    public int potionMax;
    public Image[] potionSlot;
    public Sprite potionEmpty;
    public Sprite potionFull;
    [Header("툴팁")]
    public Image toolTipUI;
    bool toolTipOn;
    [Header("오디오")]
    public AudioClip healClip;
    public Image[] decoImage;

    void Awake()
    {
        playerCombat = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
        skillCoolManager = GameObject.FindGameObjectWithTag("Player").GetComponent<SkillCoolManager>();
        skillIconPosition = skillIcon.rectTransform.anchoredPosition;
    }
    void Start()
    {
        HPUIUpdate();
        STUIUpdate();

        if (GameManager.Instance.currentPotionMax == 0)
        {
            SetPotionMax(0);

        }
        else
        {
            SetPotionMax(GameManager.Instance.currentPotionMax);
            SetCurrentPotion(GameManager.Instance.currentPotion);

        }
        UpdatePotionUI();
  
        DecoUIActivate();
    }

    void Update()
    {
        float progress = skillCoolManager.GetCooldownProgress(currentState);
        cooldownImage.fillAmount = progress;

        HPUIUpdate();
        STUIUpdate();


        if (Input.GetKeyDown(KeyCode.R) && playerCombat.currentHP < playerCombat.playerMaxHP)
        {
            UsePotion();


        }
        if (Input.GetKeyDown(KeyCode.U))
        {
            PotionUpgrade(3);

        }

        if (toolTipUI != null)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                Color color = toolTipUI.color;
                color.a = 0;
                toolTipUI.color = color;
                toolTipUI.gameObject.SetActive(false);
                Time.timeScale = 1f;
                GameManager.Instance.isPaused = false;
                GameManager.Instance.isToolTipOn = false;
            }

        }
        testhamsu();
    }

    public void UpdateUIOnBossClear(int bossesCleared)
    {
        switch (bossesCleared)
        {
            case 1:
                playerCombat.SetStats(200, 150, 20);
                break;
            case 2:
                playerCombat.SetStats(300, 200, 25);
                break;
            case 3:
                playerCombat.SetStats(playerCombat.playerMaxHP, playerCombat.playerMaxST, 30);
                break;
        }

        playerCombat.RestoreAll();
        DecoUIActivate();
    }

    void HPUIUpdate()
    {
        RectTransform hpRectTran = hpSlider.GetComponent<RectTransform>();

        hpRectTran.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 3f * playerCombat.playerMaxHP);
        hpSlider.maxValue = playerCombat.playerMaxHP;
        hpSlider.value = playerCombat.currentHP;
    }

    void STUIUpdate()
    {
        RectTransform stRectTran = stSlider.GetComponent<RectTransform>();

        stRectTran.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 2f * playerCombat.playerMaxST);
        stSlider.maxValue = playerCombat.playerMaxST;
        stSlider.value = playerCombat.currentST;
    }
    public void FadeInStart()
    {

        StartCoroutine(FadeIn());
    }
    public void FadeOutStart()
    {
        fadeImage.gameObject.SetActive(true);
        StartCoroutine(FadeOut());
    }


    public IEnumerator FadeIn()
    {

        float elapsed = 0f;
        Color color = fadeImage.color;
        color.a = 1;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            color.a = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;
        fadeImage.gameObject.SetActive(false);
    }
    private IEnumerator FadeOut()
    {

        float elapsed = 0f;

        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);

            color.a = alpha;
            fadeImage.color = color;

            yield return null;
        }

    }

        public void UpdateStateIcons(PlayerModeData current, PlayerModeData left, PlayerModeData right)
    {
        currentState = current.state;

        SetIcon(currentIcon, current.icon, new Vector2(-818.7f, 447.2f), new Vector2(100f, 100f));
        SetSideIcon(rightIcon, right, BossID.secondBoss, new Vector2(-746f, 396f));
        SetSideIcon(leftIcon, left, BossID.thirdBoss, new Vector2(-889f, 396f));
        SetFrameAndSkill(current);
    }

    // 보스를 잡아야 열리는 양옆 아이콘
    void SetSideIcon(Image image, PlayerModeData mode, BossID requiredBoss, Vector2 position)
    {
        if (GameManager.Instance.Bosses.IsCleared(requiredBoss))
            SetIcon(image, mode.icon, position, new Vector2(80f, 80f));
        else
            SetIcon(image, lockedIcon, position, new Vector2(41f, 51f));
    }

    void SetIcon(Image image, Sprite sprite, Vector2 position, Vector2 size)
    {
        image.sprite = sprite;
        image.rectTransform.anchoredPosition = position;
        SetSize(image, size);
    }

    void SetFrameAndSkill(PlayerModeData mode)
    {
        skillIcon.sprite = mode.skillIcon;
        skillIcon.rectTransform.anchoredPosition = skillIconPosition + mode.skillIconOffset;
        SetSize(skillIcon, mode.skillIconSize);

        if (mode.stateFrame == null) return;   // 화이트는 처음 틀을 그대로 쓴다

        stateFrame.sprite = mode.stateFrame;
        skillFrame.sprite = mode.skillFrame;
        stFillImage.sprite = mode.staminaBar;
    }

    void SetSize(Image image, Vector2 size)
    {
        image.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
        image.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
    }
    
    public void SetPotionMax(int newMax)
    {
        potionMax = newMax;
        GameManager.Instance.currentPotionMax = potionMax;
        UpdatePotionUI();
    }
    public void SetCurrentPotion(int current)
    {
        potionCurrent = current;
    }

    public void PotionCharging(int newMax)
    {
        potionCurrent = newMax;
        GameManager.Instance.currentPotion = potionCurrent;
        UpdatePotionUI();
    }


    void UpdatePotionUI()
    {
        for (int i = 0; i < potionSlot.Length; i++)
        {
            if (i < potionMax)
            {
                potionSlot[i].gameObject.SetActive(true); 


                if (i < potionCurrent)
                {
                    potionSlot[i].sprite = potionFull;
                }
                else
                {
                    potionSlot[i].sprite = potionEmpty;
                }
            }
            else
            {

                potionSlot[i].gameObject.SetActive(false);
            }
        }

    }
    public void potionUnlock()
    {
        if (potionMax == 0)
        {
            potionMax = 1;
            SetPotionMax(1); 
            GameManager.Instance.currentPotion = 1;
            SetCurrentPotion(1);
            UpdatePotionUI();
        }
        else if (potionMax == 1)
        {
            potionMax = 3;
            SetPotionMax(3);
            GameManager.Instance.currentPotion = 3;
            SetCurrentPotion(3);
            UpdatePotionUI();
        }
        else
        {

        }

    }

    public void UsePotion()
    {

        if (potionCurrent <= 0 || playerCombat.currentHP <= 0)
        {
            Debug.Log("포션이 없습니다.");
            return;
        }

        SoundManager.Instance.SFXPlay("Heal", healClip);

        Debug.Log("포션을 사용했습니다.");
        playerCombat.healEffectActive();

        playerCombat.Heal(40);
        
        potionCurrent--;
        GameManager.Instance.currentPotion = potionCurrent;

       
        if (potionMax == 1)
        {
           
            potionSlot[0].sprite = potionEmpty;
        }
        else if (potionMax == 3)
        {
            
            potionSlot[potionCurrent].sprite = potionEmpty;
        }
    }

    public void PotionUpgrade(int max)

    {

        potionMax = max;
        potionUnlock();
        SetCurrentPotion(potionMax);
        UpdatePotionUI();
    }

    public void ToolTipUIActive()
    {
        Debug.Log($"[ToolTip] 1. ToolTipUIActive() 호출됨. toolTipOn={toolTipOn}, toolTipUI={toolTipUI != null}");
        if (!toolTipOn && toolTipUI != null)
        {
            toolTipUI.gameObject.SetActive(true);

            Time.timeScale = 0f;         
            GameManager.Instance.isPaused = true;
            GameManager.Instance.isToolTipOn = true;
            StartCoroutine(ToolTipUICoroutine());
        }
        else
        {
            Debug.LogWarning("[ToolTip] 2. 조건 실패로 코루틴 실행 안 함!");
        }


    }

    IEnumerator ToolTipUICoroutine()
    {
        float elapsed = 0;
        float duration = 0.5f;

        Color og = toolTipUI.color;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float newA = Mathf.Lerp(0, 1, elapsed / duration);
            toolTipUI.color = new Color(og.r, og.g, og.b, newA);
            yield return null;
        }
        toolTipOn = true;
    }
    bool testbool = false;

    void testhamsu()
    {
    #if UNITY_EDITOR
            if (testbool || !Input.GetKey(KeyCode.F3) || !Input.GetKeyDown(KeyCode.F4)) return;
            testbool = true;

            for (int i = 1; i <= 3; i++)
            GameManager.Instance.ClearBoss((BossID)i);
    #endif
    }
    public void DecoUIActivate()
    {
        int decoint = 0;
        if (GameManager.Instance.Bosses.ClearedCount == 0)
        {
            decoint = 0;
        }
        else if (GameManager.Instance.Bosses.ClearedCount == 1)
        {
            decoint = 2;
        }
        else if (GameManager.Instance.Bosses.ClearedCount == 2)
        {
            decoint = 5;
        }
        else
        {
            decoint = 5;
        }

        for (int i = 0; i < decoint; i++)
            {
                decoImage[i].gameObject.SetActive(true);
            }
    }
}
