using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum PlayerState
{
    Blue = 1,
    Yellow = 2,
    Purple = 3,
    White = 0
}

public class AnimatorConverter : MonoBehaviour
{

    [SerializeField]
    
    public PlayerState currentState{ get; private set; }
    public PlayerState rightState{ get; private set; }
    public PlayerState leftState{ get; private set; }

    


    [Header("모드 데이터")]
    [SerializeField] private PlayerModeData[] modes;

    [Header("애니메이터")]
    public Animator animator;
    public Animator changeAnimator;
    PlayerController playerController;
    PlayerCombat playerCombat;
    
    public bool converting = false;

    [Header("트레일 렌더러")]
    public GameObject trailObj;
    public TrailRenderer trail;

    SpriteRenderer spriteRenderer;

    private Material changeMaterial;

    UIManager uIManager;

    private PlayerModeData currentMode;
    void Awake()
    {
        animator = GetComponent<Animator>();
        
        trail = GetComponentInChildren<TrailRenderer>();
        playerController = GetComponent<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCombat = GetComponent<PlayerCombat>();
        changeAnimator = transform.Find("Effect").GetComponent<Animator>();
        changeMaterial = changeAnimator.GetComponent<SpriteRenderer>().material;

        uIManager = GameObject.Find("GameManager").GetComponent<UIManager>();
        
        
    }
    void Start()
    {
        if (SceneManager.GetActiveScene().name == "Stage00" || SceneManager.GetActiveScene().name == "Stage01")
        {
            currentState = PlayerState.White;
        }
        else if (GameManager.Instance != null)
        {
            currentState = GameManager.Instance.LoadPlayerState();
        }

        else
        {
            Debug.LogWarning("게임매니저 안보임");

        }
        changeAnimator.gameObject.SetActive(false);



        if (currentState != PlayerState.White)
            SetupNeighbors(currentState);

        ApplyState(currentState);

        uIManager.UpdateStateIcons(currentState, leftState, rightState);

        
        animator.SetInteger("CurrentMode", (int)currentState);

    }
    void Update()
    {
        
        if (currentState != PlayerState.White && !playerCombat.isAttacking) animationChager();
        
        if(playerController.isDashing || playerCombat.isDamaged ||playerCombat.isDied)
        {
            trail.gameObject.SetActive(false);
        }
        else
            trail.gameObject.SetActive(true);
    }

    public void UnlockState(int bossIndex)
    {
        if (bossIndex == 1)
        {            
            currentState = PlayerState.Blue;
            SetupNeighbors(currentState);
            ApplyState(currentState);
            uIManager.UpdateStateIcons(currentState, leftState, rightState);
            uIManager.SetCurrentPlayerState(PlayerState.Blue);
           
            GameManager.Instance.SavePlayerState(currentState);
            animator.SetInteger("CurrentMode", 1);
        }
        else if (bossIndex == 2)
        {
            SetupNeighbors(currentState);
            uIManager.UpdateStateIcons(currentState, leftState, rightState);

            
        }
        else if (bossIndex == 3)
        {
            SetupNeighbors(currentState);
            uIManager.UpdateStateIcons(currentState, leftState, rightState);

            
        }
    }

    void animationChager()
    {
        if (currentState == PlayerState.White) return;
        
        if (Input.GetKeyDown(KeyCode.Q) && GameManager.Instance.Bosses.IsCleared(BossID.thirdBoss) && !playerCombat.isCharging)
        {
            changeAnimator.gameObject.SetActive(true);
            SwapState(leftState);
            
        }
        else if (Input.GetKeyDown(KeyCode.E) && GameManager.Instance.Bosses.IsCleared(BossID.secondBoss) && !playerCombat.isCharging)
        {
            changeAnimator.gameObject.SetActive(true);
            SwapState(rightState);
            
        }
    }

    void SwapState(PlayerState targetState)
    {
        if (currentState == PlayerState.White || !GameManager.Instance.Bosses.IsCleared(BossID.secondBoss)) return;
        if (converting || currentState == targetState) return;

        StartCoroutine(ConvertTime(0.5f)); 
        StartCoroutine(SpriteEnable());

        if(leftState == targetState)
        {
            PlayerState temp = currentState;
            currentState = leftState;
            uIManager.currentState = leftState;
            leftState = temp;
        }
        else if(rightState == targetState)
        {
            PlayerState temp = currentState;
            currentState = rightState;
            uIManager.currentState = rightState;
            rightState = temp;
        }
        ApplyState(currentState);
        uIManager.UpdateStateIcons(currentState, leftState, rightState);
        changeAnimator.SetTrigger(currentMode.changeTrigger);
        GameManager.Instance.SavePlayerState(currentState);
    }

    void SetupNeighbors(PlayerState state)
    {
       
        if (!GameManager.Instance.Bosses.IsCleared(BossID.secondBoss)) { leftState = rightState = state; return; }

        switch (state)
        {
            case PlayerState.Blue:
                leftState = PlayerState.Purple;
                rightState = PlayerState.Yellow;
                break;
            case PlayerState.Yellow:
                leftState = PlayerState.Blue;
                rightState = PlayerState.Purple;
                break;
            case PlayerState.Purple:
                leftState = PlayerState.Yellow;
                rightState = PlayerState.Blue;
                break;
        }
    }

    void ApplyState(PlayerState state)
    {
        currentMode = FindMode(state);

        animator.runtimeAnimatorController = currentMode.animator;
        animator.SetInteger("CurrentMode", (int)state);
        spriteRenderer.material = currentMode.emissionMaterial;
        trail.material = currentMode.trailMaterial;
        trailObj.transform.localPosition = currentMode.trailPosition;
        changeMaterial.SetColor("_Color", currentMode.changeColor);
    }

    PlayerModeData FindMode(PlayerState state)
    {
        foreach (PlayerModeData mode in modes)
            if (mode.state == state) return mode;

        Debug.LogError($"{state} 모드 데이터가 없습니다. Player 프리팹의 Modes를 확인하세요.");
        return null;
    }

    IEnumerator ConvertTime(float delay)
    {
        converting = true;
        
        yield return new WaitForSeconds(delay);
        
        converting = false;
    }
    IEnumerator SpriteEnable()
    {
        spriteRenderer.enabled = false;
        yield return Wait.Seconds(0.25f);
        spriteRenderer.enabled = true;
    }
}
