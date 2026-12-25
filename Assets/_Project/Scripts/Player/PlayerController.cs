using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private const float DashStamina = 15f;
    private const float DashSpeed = 40f;
    private const float DashTime = 0.23f;
    private const int PlayerLayer = 7;
    private const int InvincibleLayer = 9;

    [Header("플레이어 스테이터스 조절")]

    public float walkSpeed = 3;

    public float jumpForce = 20f;
    public int jumpCount = 0;

    public float dashCoolDown = 0.9f;
 

    [SerializeField]
    float originalGravity = 8;

    public float lastMoveDirc = 1f;


 
    public bool isDashing = false;
    private MoveLock pauseLocks;
    public bool IsPaused => pauseLocks != MoveLock.None;
    private bool isDashAble = true;

    CapsuleCollider2D playerCollider;



    public GameObject backLight;
    public GameObject shadow;
    private Rigidbody2D rigid;
    private Animator animator;


    PlayerCombat playerCombat;
    AnimatorConverter animCon;
    public UIManager uiManager;

    public PooledObject jumpEffect;
    string currentSceneName;

    public AudioClip dashClip;

    public PhysicsMaterial2D groundedMat;
    public PhysicsMaterial2D slipperyMat;

    public LayerMask platformLayer;
 



    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        rigid = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        playerCombat = GetComponent<PlayerCombat>();
        
        animCon = GetComponent<AnimatorConverter>();
        uiManager = GameObject.Find("GameManager").GetComponent<UIManager>();
        currentSceneName = SceneManager.GetActiveScene().name;
        playerCollider = GetComponent<CapsuleCollider2D>();

    }

    private MoveLock GetLocks()
    {
        MoveLock locks = pauseLocks;

        if (playerCombat.isDied) locks |= MoveLock.Dead;
        if (playerCombat.isAttacking) locks |= MoveLock.Attacking;
        if (playerCombat.isKnockedBack) locks |= MoveLock.Knockback;
        if (isDashing) locks |= MoveLock.Dashing;
        if (playerCombat.isSkillUsing) locks |= MoveLock.Skill;
        if (animCon.converting) locks |= MoveLock.Converting;

        return locks;
    }

    // mask에 적은 이유 중 하나라도 걸려 있는지
    private static bool Has(MoveLock locks, MoveLock mask) => (locks & mask) != 0;

    private void FixedUpdate()
    {
        MoveLock locks = GetLocks();

        if (Has(locks, MoveLock.Paused))
        {
            rigid.linearVelocity = new Vector2(0, rigid.linearVelocity.y);
            playerCollider.sharedMaterial = groundedMat;
            return;
        }

        // 공격, 넉백, 대시, 스킬은 속도를 각자 정하므로 건드리지 않는다
        if (Has(locks, MoveLock.Dead | MoveLock.Attacking | MoveLock.Knockback | MoveLock.Dashing | MoveLock.Skill)) return;

        if (Has(locks, MoveLock.Converting))
        {
            rigid.linearVelocity = Vector2.zero;
            return;
        }

        float moveDirection = Input.GetAxisRaw("Horizontal");
        animator.SetBool("isWalking", moveDirection != 0);
        rigid.linearVelocity = new Vector2(moveDirection * walkSpeed, rigid.linearVelocity.y);
    }





    private void Update()
    {

        MoveLock locks = GetLocks();

        if (Has(locks, MoveLock.Paused | MoveLock.Dead | MoveLock.Converting)) return;

        Collider2D ground = CheckGrounded().collider;
        bool isBoard = ground != null && (platformLayer & (1 << ground.gameObject.layer)) != 0;
        bool isPassingBoard = isBoard && rigid.linearVelocityY > 0.01f;
        bool isGrounded = ground != null && !isPassingBoard;
        shadow.SetActive(isGrounded);

        if (Has(locks, MoveLock.Dashing | MoveLock.Attacking))
        {
            playerCollider.sharedMaterial = groundedMat;
            animator.SetBool("isWalking", false);
            return;
        }

        if (currentSceneName != "Stage07") backLight.gameObject.SetActive(true);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (Input.GetKey(KeyCode.S)) StartCoroutine(DownJump());
            else if (jumpCount == 0 && !Has(locks, MoveLock.Skill)) Jump();
        }
        else if (Input.GetKeyUp(KeyCode.Space) && rigid.linearVelocity.y > 0)
        {

            rigid.linearVelocity *= 0.5f;
        }
        
        if (Input.GetButtonUp("Horizontal"))
        {
            rigid.linearVelocity = new Vector2(rigid.linearVelocity.normalized.x * 0.5f, rigid.linearVelocity.y);

        }

        if (Input.GetButton("Horizontal"))
        {
            if (Has(locks, MoveLock.Skill)) return;

            float moveDirection = Input.GetAxisRaw("Horizontal");
            if (moveDirection != 0)
            {
                lastMoveDirc = moveDirection;
                transform.localScale = new Vector3(moveDirection, transform.localScale.y, transform.localScale.z);
            }

        }

        if (isPassingBoard) rigid.position += Vector2.up * 0.05f;

        playerCollider.sharedMaterial = isGrounded ? groundedMat : slipperyMat;

        if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D))
        { 
            animator.SetBool("isWalking", false);

 
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        TryDash();
    }
    void Jump()
    {
        jumpCount++;
        animator.ResetTrigger("Attack");
        animator.SetTrigger("Jump");

        rigid.linearVelocity = Vector2.zero;
        rigid.AddForce(new Vector2(0, jumpForce));

        HitUtility.SpawnEffect(jumpEffect, transform.position + new Vector3(0, 0.5f, 0), 1f, false);
    }

    IEnumerator DownJump()
    {
        float distance = playerCollider.bounds.extents.y + 0.1f;
        Collider2D board = Physics2D.Raycast(playerCollider.bounds.center, Vector2.down, distance, platformLayer).collider;
        if (board == null) yield break;

        Physics2D.IgnoreCollision(playerCollider, board, true);
        yield return Wait.Seconds(0.3f);
        if (board != null) Physics2D.IgnoreCollision(playerCollider, board, false);
    }

    public void PlayerDie()
    {


        backLight.gameObject.SetActive(false);
        shadow.gameObject.SetActive(false);
        StartCoroutine(Respawn());
    }
    IEnumerator Respawn()
    {
        GameManager.Instance.currentPotion = GameManager.Instance.currentPotionMax;
        GameManager.Instance.playerInstanceCurrentHP = GameManager.Instance.playerInstanceMaxHP;
        GameManager.Instance.playerInstanceCurrentST = GameManager.Instance.playerInstanceMaxST;

        string sceneName = currentSceneName;
        uiManager.FadeOutStart();
        yield return Wait.Seconds(2);
        

        if (sceneName == "Stage04.5")
            GameManager.Instance.SavePlayerState(PlayerState.Blue);

        GameManager.Instance.MoveScene(RespawnTable.GetScene(sceneName));
    }
    void TryDash()
    {
        if (!Input.GetKeyDown(KeyCode.LeftShift) || !isDashAble) return;
        if (!playerCombat.TryUseStamina(DashStamina)) return;

        StartCoroutine(Dash(lastMoveDirc));
        StartCoroutine(DashCoolTimeCheck());
    }

    IEnumerator Dash(float direction)
    {
        isDashing = true;
        gameObject.layer = InvincibleLayer;
        transform.rotation = Quaternion.identity;
        animator.SetTrigger("Dash");
        SoundManager.Instance.SFXPlay("Dash", dashClip);

        // 처음엔 빠르게, 끝으로 갈수록 느려진다
        rigid.gravityScale = 0;
        float elapsedTime = 0f;
        while (elapsedTime < DashTime)
        {
            float speed = Mathf.Lerp(DashSpeed, 0f, elapsedTime / DashTime);
            rigid.linearVelocity = new Vector2(direction * speed, 0);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        rigid.gravityScale = originalGravity;
        transform.rotation = Quaternion.identity;
        isDashing = false;

        // 대시가 끝나도 잠깐 더 무적
        yield return Wait.Seconds(0.37f);
        gameObject.layer = PlayerLayer;
    }

    IEnumerator DashCoolTimeCheck()
    {
        isDashAble = false;
        yield return new WaitForSeconds(dashCoolDown);
        isDashAble = true;


    }

    private void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.contacts[0].normal.y > 0.7f)
        {
            jumpCount = 0;
            animator.ResetTrigger("Attack");
            animator.ResetTrigger("Jump");
            shadow.gameObject.SetActive(true);
        }


    }


    public void PlayerIdlePlay()
    {
        animator.Play("Idle");
        animator.ResetTrigger("Attack");
        animator.SetBool("isWalking", false);
        animator.ResetTrigger("Dash");
        animator.SetInteger("CurrentMode", (int)animCon.currentState);
    }
    public void Lock(MoveLock reason) => pauseLocks |= reason;

    // 자기가 건 이유만 푼다. 다른 이유가 남아 있으면 계속 멈춰 있다
    public void Unlock(MoveLock reason)
    {
        pauseLocks &= ~reason;
        animator.SetInteger("CurrentMode", (int)animCon.currentState);
    }

    [SerializeField]
    private LayerMask groundLayers;

    [Header("Ground Check")]
    public float groundWidthMultiplier = 0.5f; 
    public float groundCheckBuffer = 0.05f;
    private RaycastHit2D CheckGrounded()
    {
 

 
        float boxWidth = playerCollider.size.x * groundWidthMultiplier;
        Vector2 boxSize = new Vector2(boxWidth, 0.1f);

 
        float playerHalfHeight = playerCollider.size.y / 2f;
        float boxHalfHeight = boxSize.y / 2f;

        Vector2 boxOrigin = (Vector2)transform.position + playerCollider.offset;
        boxOrigin.y -= (playerHalfHeight - boxHalfHeight); 

 
        float castDistance = groundCheckBuffer;

 
        RaycastHit2D hit = Physics2D.BoxCast(
            boxOrigin, 
            boxSize, 
            0f, 
            Vector2.down, 
            castDistance, 
            groundLayers 
        );

 
        return hit;
    }
    
    private void OnDrawGizmosSelected()
    {
 
        if (playerCollider == null) return;

 
        Vector2 boxOrigin = (Vector2)transform.position + playerCollider.offset;
        float boxWidth = playerCollider.size.x * groundWidthMultiplier;
        Vector2 boxSize = new Vector2(boxWidth, 0.1f);
        float castDistance = (playerCollider.size.y / 2f) - (boxSize.y / 2f) + groundCheckBuffer;

 
        Vector2 endBoxOrigin = boxOrigin + Vector2.down * castDistance;

 
 
        if (Application.isPlaying && CheckGrounded())
            Gizmos.color = Color.green;
        else
            Gizmos.color = Color.red;

 
        Gizmos.DrawWireCube(boxOrigin, boxSize);

 
        Gizmos.DrawWireCube(endBoxOrigin, boxSize);

 
        Gizmos.DrawLine(boxOrigin + new Vector2(-boxWidth / 2, -boxSize.y / 2), endBoxOrigin + new Vector2(-boxWidth / 2, -boxSize.y / 2));
        Gizmos.DrawLine(boxOrigin + new Vector2(boxWidth / 2, -boxSize.y / 2), endBoxOrigin + new Vector2(boxWidth / 2, -boxSize.y / 2));
        Gizmos.DrawLine(boxOrigin + new Vector2(-boxWidth / 2, boxSize.y / 2), endBoxOrigin + new Vector2(-boxWidth / 2, boxSize.y / 2));
        Gizmos.DrawLine(boxOrigin + new Vector2(boxWidth / 2, boxSize.y / 2), endBoxOrigin + new Vector2(boxWidth / 2, boxSize.y / 2));
    }

}
