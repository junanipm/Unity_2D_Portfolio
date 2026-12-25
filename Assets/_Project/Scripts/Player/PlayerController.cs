using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine.SceneManagement;
  
using UnityEngine;
using UnityEngine.EventSystems;
  


public class PlayerController : MonoBehaviour
{
    [Header("플레이어 스테이터스 조절")]

    public float walkSpeed = 3;

    public float jumpForce = 20f;
    public int jumpCount = 0;

    public float dashCoolDown = 0.9f;
 

    [SerializeField]
    float originalGravity = 8;


    private bool isGrounded = false;
    private bool playerOnBoard = false;
    public float lastMoveDirc = 1f;


 
    public bool isDashing = false;
    private MoveLock pauseLocks;
    public bool IsPaused => pauseLocks != MoveLock.None;
    private bool isDashAble = true;

    private Collider2D currentBoard = null;
    CapsuleCollider2D playerCollider;



    public GameObject backLight;
    public GameObject shadow;
    private Rigidbody2D rigid;
    private Animator animator;
    SpriteRenderer spriteRenderer;

    PlayerCombat playerCombat;
    TrailRenderer dashTrail;
    AnimatorConverter animCon;
    public UIManager uiManager;
    public GameObject jumpEffect;

    GameManager gameManager;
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
        spriteRenderer = GetComponent<SpriteRenderer>();

        gameManager = GameManager.Instance;
        playerCombat = GetComponent<PlayerCombat>();
        dashTrail = GetComponent<TrailRenderer>();
        animCon = GetComponent<AnimatorConverter>();
        uiManager = GameObject.Find("GameManager").GetComponent<UIManager>();
        currentScene = SceneManager.GetActiveScene();
        currentSceneName = currentScene.name;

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

        if (Has(locks, MoveLock.Dashing | MoveLock.Attacking))
        {
            playerCollider.sharedMaterial = groundedMat;
            animator.SetBool("isWalking", false);
            return;
        }

        if (currentSceneName != "Stage07") backLight.gameObject.SetActive(true);

        if (Input.GetKeyDown(KeyCode.Space) && !Input.GetKey(KeyCode.S) && !Has(locks, MoveLock.Skill)) 
        {

            if (jumpCount == 0)
            {
                animator.ResetTrigger("Attack");
                animator.SetTrigger("Jump");

                jumpCount++;
                rigid.linearVelocity = Vector2.zero;
                rigid.AddForce(new Vector2(0, jumpForce));
                shadow.gameObject.SetActive(false);
                GameObject jumpeffectobj = Instantiate(jumpEffect, gameObject.transform.position + new Vector3(0, 0.5f, 0), quaternion.identity);
                Destroy(jumpeffectobj, 1f);
            }


        }
        else if (Input.GetKeyUp(KeyCode.Space) && rigid.linearVelocity.y > 0) 
        {
            rigid.linearVelocity = rigid.linearVelocity * 0.5f;

        }
        if (Input.GetKeyDown(KeyCode.Space) && Input.GetKey(KeyCode.S))
        {
            StartCoroutine(DownJump());
        }


        if (Input.GetButtonUp("Horizontal"))
        {
            rigid.linearVelocity = new Vector2(rigid.linearVelocity.normalized.x * 0.5f, rigid.linearVelocity.y);

        }

        if (Input.GetButton("Horizontal"))
        {
            if (Has(locks, MoveLock.Skill)) return;

            if (!isDashing)
            {
                float moveDirection = Input.GetAxisRaw("Horizontal");
                if (moveDirection != 0)
                {
                    transform.localScale = new Vector3(1f * moveDirection, transform.localScale.y, transform.localScale.z);

                }
                if (moveDirection != 0)
                {
                    lastMoveDirc = moveDirection;
                }
            }

        }

        RaycastHit2D groundHit = CheckGrounded();
    
 
        bool isHitGround = groundHit.collider != null;
        
 
        bool isGoingUp = rigid.linearVelocityY > 0.01f;
        float verticalBumpAmount = 0.05f;
 
        if (isHitGround)
        {
 
 
            bool hitOneWayPlatform = platformLayer == (platformLayer | (1 << groundHit.collider.gameObject.layer));

            if (isGoingUp && hitOneWayPlatform)
            {
 
 
 
                isGrounded = false;
                rigid.position += Vector2.up * verticalBumpAmount;
            }
            else
            {
 
                isGrounded = true;
            }
        }
        else
        {
 
            isGrounded = false;
        }


        if (Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.D))
        { 
            animator.SetBool("isWalking", false);

 
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        DashControl(15);
        isGrounded = CheckGrounded();

        if (isGrounded)
        {
            playerCollider.sharedMaterial = groundedMat;
 
        }
        else
        {
            playerCollider.sharedMaterial = slipperyMat;
        }

        
    }
    Scene currentScene;

    IEnumerator DownJump()
    {
        LayerMask boardLayerMask = 1 << LayerMask.NameToLayer("Board");

        Vector2 rayOrigin = playerCollider.bounds.center;
        float rayDistance = playerCollider.bounds.extents.y + 0.1f; 

        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.down, rayDistance, boardLayerMask);

 
        Debug.DrawRay(rayOrigin, Vector2.down * rayDistance, Color.red, 1.0f);



        if (hit.collider != null)
        {
            
 
            Physics2D.IgnoreCollision(playerCollider, hit.collider, true);

 
            yield return Wait.Seconds(0.3f);

 
            if (hit.collider != null)
            {
                Physics2D.IgnoreCollision(playerCollider, hit.collider, false);
            }
        }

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

        currentScene = SceneManager.GetActiveScene();
        string sceneName = currentScene.name;
        uiManager.FadeOutStart();
        yield return Wait.Seconds(2);
        

        if (sceneName == "Stage04.5")
            GameManager.Instance.SavePlayerState(PlayerState.Blue);

        GameManager.Instance.MoveScene(RespawnTable.GetScene(sceneName));
    }
    void DashControl(float dashST)
    {

        if (Input.GetKeyDown(KeyCode.LeftShift) && isDashAble && playerCombat.TryUseStamina(dashST))
        {

            isDashing = true;
            float moveDirection = Input.GetAxisRaw("Horizontal");

            animator.SetTrigger("Dash");
            gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);

            gameObject.layer = 9;

            StartCoroutine(Dash(lastMoveDirc));
            StartCoroutine(DashCoolTimeCheck());
        }
    }

    IEnumerator Dash(float dasDirc)
    {

        isDashing = true;
        SoundManager.Instance.SFXPlay("Dash", dashClip);
        float dashSpeed = 40f; 
        float dashTime = 0.23f; 
        float elapsedTime = 0f; 

        rigid.linearVelocity = Vector2.zero;
        rigid.gravityScale = 0;
        gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);

        while (elapsedTime < dashTime)
        {
            float t = elapsedTime / dashTime;
            float currentSpeed = Mathf.Lerp(dashSpeed, 0f, t);
            rigid.linearVelocity = new Vector2(dasDirc * currentSpeed, 0);

            elapsedTime += Time.deltaTime;

            yield return null;

        }

        rigid.gravityScale = originalGravity;

        isDashing = false;

        gameObject.transform.rotation = Quaternion.Euler(0, 0, 0);

        yield return Wait.Seconds(0.37f);
        gameObject.layer = 7;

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
            isGrounded = true;


            jumpCount = 0;
            animator.ResetTrigger("Attack");
            animator.ResetTrigger("Jump");
            shadow.gameObject.SetActive(true);
        }


    }
    private void OnCollisionExit2D(Collision2D collision) 
    {

        isGrounded = false;
        animator.SetBool("isGrounded", false);
        shadow.gameObject.SetActive(false);
        if (collision.collider.CompareTag("Board"))
        {
            playerOnBoard = false;
 
            currentBoard = null;
            shadow.gameObject.SetActive(false);
        }
    }
    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.collider.CompareTag("Board"))
        {
 
            playerOnBoard = true;
            currentBoard = other.collider;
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
