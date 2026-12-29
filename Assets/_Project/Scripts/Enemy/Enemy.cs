using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Random = UnityEngine.Random;
public class Enemy : MonoBehaviour, IDamageable
{

    public bool IsAlive => !enemyDead;
    public Vector3 Position => transform.position;

    public void TakeDamage(in DamageInfo info)
    {
        if (enemyDead) return;   // 죽은 뒤 다시 맞는 것 차단

        enemyLife -= info.Amount;
        CancelAttack();

        if (hurtCoroutine != null) StopCoroutine(hurtCoroutine);
        hurtCoroutine = StartCoroutine(Hurt(info.Knockback));
        animator.SetTrigger("EnemyHit");

        if (enemyLife <= 0) EnemyDieTrigger();
    }

    protected Rigidbody2D rigid;
    protected SpriteRenderer spriteRenderer;
    protected Animator animator;
    protected EnemyEffect enemyEffect;
    public int movementFlag = 1; 
    public PlayerCombat playerCombat;
    public Collider2D attackCol;
    public Vector3 firstPoint;
    public Vector3 secondPoint;
    protected GameObject traceTarget;
    protected int nextMove;
    [SerializeField]
    protected float enemySpeed = 1f;
    [SerializeField]
    protected float chasingSpeed = 3f;
    [SerializeField]
    protected float enemyLife = 100;
    [SerializeField]
    private LayerMask groundLayer;
    [SerializeField]
    private float groundDistance = 1.5f;
    [SerializeField]
    protected float groundCheckDistance = 0.1f;

    [SerializeField]
    protected float stopChasingDistance = 0.2f;
    [SerializeField]
    protected float maxTraceYDistance = 3.0f;

    protected bool enemyDamaged = false;

    protected bool enemyDead = false;

    protected bool isChanging = false;
    protected bool isTracing = false;
    protected bool isAttacking;
    protected float nextAttackTime;
    protected bool hasAttacked => Time.time < nextAttackTime;
    public int enemyAttackP = 10;
    [Header("오디오")]
    public AudioClip audioClip;

    

    protected virtual void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        enemyEffect = GetComponentInChildren<EnemyEffect>();
        firstPoint.y = gameObject.transform.position.y;
        secondPoint.y = gameObject.transform.position.y;
        firstPoint.x = gameObject.transform.position.x - 5;
        secondPoint.x = gameObject.transform.position.x + 5;
    }
    protected virtual void Start()
    {
        playerCombat = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
        animator.SetBool("isMoving", true);
        attackCol.enabled = false;
    }

    protected virtual void FixedUpdate()
    {
        if (isAttacking || enemyDamaged || enemyDead) return;
        Move();
        if (!isTracing)
        {
            if (IsGrounded() && !IsGroundAhead())
            {
                Debug.Log("낭떠러지 감지 → 방향 전환");
                ChangeDirection();
            }

            MovementChange();
        }


    }
    protected virtual void Update()
    {
        if (enemyDead) return;

        if (!hasAttacked && traceTarget != null)
        {
            float absDist = Mathf.Abs(rigid.position.x - traceTarget.transform.position.x);
            float distY = Mathf.Abs(rigid.position.y - traceTarget.transform.position.y);
            if (absDist <= 1.5f && distY <= 1f)
            {
                animator.SetTrigger("EnemyAttack");
            }
        }



    }
    protected virtual void MovementChange()
    {
        if (isChanging) return;

        

        if (MathF.Abs(transform.position.x - firstPoint.x) <= 0.1f)
        {
            StartCoroutine(ChangeMovement(2));
        }
        else if (MathF.Abs(transform.position.x - secondPoint.x) <= 0.1f)
        {
            StartCoroutine(ChangeMovement(1));
        }
    }
    protected virtual void Move()
    {
        Vector3 moveVelocity = Vector3.zero;
        string dist = "";
        
        bool shouldMove = false; 

        if (isTracing && traceTarget != null)
        {
            Vector3 playerPos = traceTarget.transform.position;
            
            float distanceToPlayerX = Mathf.Abs(transform.position.x - playerPos.x);

            float distanceToPlayerY = Mathf.Abs(transform.position.y - playerPos.y);

            if (distanceToPlayerY <= maxTraceYDistance && distanceToPlayerX > stopChasingDistance)
            {
                shouldMove = true; 
                dist = (playerPos.x < transform.position.x) ? "Left" : "Right";
            }

            animator.SetBool("isRunning", shouldMove);
            animator.SetBool("isMoving", shouldMove); 
        }
        else 
        {
            if (movementFlag == 1)
            {
                dist = "Left";
                shouldMove = true;
            }
            else if (movementFlag == 2)
            {
                dist = "Right";
                shouldMove = true;
            }
            animator.SetBool("isMoving", shouldMove);
            animator.SetBool("isRunning", false);
        }


        if (dist == "Left")
        {
            moveVelocity = Vector3.left;
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (dist == "Right")
        {
            moveVelocity = Vector3.right;
            transform.localScale = new Vector3(-1, 1, 1);
        }
        
        float speed = isTracing ? chasingSpeed : enemySpeed;
        Vector2 newPosition = rigid.position + (Vector2)(moveVelocity * speed * Time.fixedDeltaTime);
        rigid.MovePosition(newPosition);
    }

    protected virtual IEnumerator ChangeMovement(int wayPoint)
    {

        isChanging = true;
        movementFlag = 0;
        animator.SetBool("isMoving", false);
        yield return Wait.Seconds(2f);
        isChanging = false;
        yield return Wait.Seconds(0.5f);
        movementFlag = wayPoint;

        animator.SetBool("isMoving", true);
    }

    protected virtual bool IsGrounded()
    {
        Vector2 origin = new Vector2(transform.position.x, transform.position.y);
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundCheckDistance, groundLayer);
        Debug.DrawRay(origin, Vector2.down * groundCheckDistance, Color.blue);
        return hit.collider != null;
    }

    protected virtual bool IsGroundAhead()
    {
        float directionX = (movementFlag == 1) ? -1f : 1f;
        Vector2 origin = new Vector2(transform.position.x + directionX * 0.5f, transform.position.y);

        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, groundDistance, groundLayer);
        Debug.DrawRay(origin, Vector2.down * groundDistance, Color.red);

        return hit.collider != null;
    }
    protected virtual void ChangeDirection()
    {
        if (movementFlag == 1) movementFlag = 2;
        else if (movementFlag == 2) movementFlag = 1;
    }

        // ── 자식이 바꿀 수 있는 부분 ──
    protected virtual float HurtTime => 0.5f;
    protected virtual void SetHurt(bool hurt) => enemyDamaged = hurt;

    // 맞으면 하던 공격을 취소하고, 바로 다시 공격할 수 있게 한다
    protected virtual void CancelAttack()
    {
        if (!isAttacking) return;

        animator.ResetTrigger("EnemyAttack");
        animator.Play("Knight_Idle_Anim");
        isAttacking = false;
        attackCol.enabled = false;
        nextAttackTime = 0f;
    }

    private Coroutine hurtCoroutine;

    private IEnumerator Hurt(float knockback)
    {
        SetHurt(true);

        // 쫓던 대상의 반대쪽으로 밀려난다
        float direction = 0f;
        if (isTracing && traceTarget != null)
            direction = Mathf.Sign(transform.position.x - traceTarget.transform.position.x);

        rigid.linearVelocity = new Vector2(direction * knockback, 10);

        yield return Wait.Seconds(HurtTime);
        SetHurt(false);
    }

    protected virtual void EnemyDieTrigger()
    {
        if (enemyLife <= 0)
        {
            StartCoroutine(EnemyDie());
            enemyDead = true;
        }
    }
    protected virtual IEnumerator EnemyDie()
    {
        animator.SetTrigger("EnemyDie");
        gameObject.layer = 11;
        yield return Wait.Seconds(2f);
        Destroy(gameObject);

    }

    public virtual void OnFindTargetInRange(GameObject gameObject)
    {

        var player = gameObject.GetComponent<PlayerCombat>();
        if (player != null)
        {
            if (!isTracing && Mathf.Abs(rigid.position.y - player.transform.position.y) < 1f)
            {
                isTracing = true;
                traceTarget = gameObject;
                animator.SetBool("isRunning", true);


                if (transform.position.x < gameObject.transform.position.x)
                {
                    nextMove = 1;
                }
                else
                {
                    nextMove = -1;
                }


            }
        }
    }

    public virtual void OnTargetLost()
    {
        if (isTracing )
        {
            isTracing = false;
            traceTarget = null;
            animator.SetBool("isRunning", false);
            firstPoint.x = transform.position.x - 5;
            secondPoint.x = transform.position.x + 5;
            StartCoroutine(ChangeMovement(1));
        }
    }

    protected virtual void EnemyAttackReady()
    {
        isAttacking = true;
        nextAttackTime = Time.time + 2f; 
    }
    protected virtual void EnemyAttack()
    {
        attackCol.enabled = true;

    }

    protected virtual void EnemyAttackEnd()
    {
        attackCol.enabled = false;
        isAttacking = false;

    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (attackCol.enabled && other.CompareTag("Player"))
        {
            PlayerCombat player = other.GetComponent<PlayerCombat>();
            if (player != null)
            {
                player.TakeDamage(gameObject.transform.position, enemyAttackP * 2);
            }
            
        }
    }
    
    public virtual void EnemySoundPlay()
    {
        SoundManager.Instance.SFXPlay("Attack", audioClip);
    }
    
}