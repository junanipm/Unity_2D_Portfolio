using System.Collections;
using UnityEngine;

public class Enemy_Lantern : Enemy
{
    public AudioClip audioClip2;
    protected bool isFireAttacking;
    private float nextFireTime;
    private bool hasFireAttacked => Time.time < nextFireTime;
    public Collider2D fireCol;
    
    protected override void Awake()
    {
        base.Awake();
        isFireAttacking = false;
    }
    protected override void Start()
    {
        base.Start();
        fireCol.enabled = false;
    }
    protected override void FixedUpdate()
    {
        if(isAttacking || enemyDamaged ||isFireAttacking ||enemyDead) return;
        if (!isTracing)
        {

            if (!IsGroundAhead() &&IsGrounded())
            {
                Debug.Log("낭떠러지 감지 → 방향 전환");
                ChangeDirection();
            }

            MovementChange();
        }
        if(!enemyDamaged || !isAttacking ||!isFireAttacking)
            Move();
    }
    protected override void Update()
    {   if(enemyDead) return;
        if(!hasAttacked && traceTarget != null && !enemyDamaged)
        {
            float absDist = Mathf.Abs(rigid.position.x - traceTarget.transform.position.x);
            float distY = Mathf.Abs(rigid.position.y - traceTarget.transform.position.y);


            if (absDist <= 1.5f && !isFireAttacking && distY <= 1f)
            {

                animator.SetTrigger("EnemyAttack");
                animator.SetBool("EnemyFire", false);
            }
            else if (absDist > 1.5f && absDist <= 3f && !hasFireAttacked && distY <= 1f)
            {
                animator.SetTrigger("EnemyAttack");
                animator.SetBool("EnemyFire", true);

            }
        }
        
    }
    protected override void CancelAttack()
    {
        if (!isAttacking && !isFireAttacking) return;

        animator.Rebind();   // 애니메이션을 처음 상태로 되돌린다
        isAttacking = false;
        isFireAttacking = false;
        attackCol.enabled = false;
        fireCol.enabled = false;
        nextAttackTime = 0f;
    }

    // 랜턴은 맞는 동안 빨갛게 변한다
    protected override void SetHurt(bool hurt)
    {
        base.SetHurt(hurt);
        spriteRenderer.color = hurt ? Color.red : Color.white;
    }
    public override void OnTargetLost()
    {
        if (isTracing)
        {
            isTracing = false;
            traceTarget = null;
 
            firstPoint.x = transform.position.x - 5;
            secondPoint.x = transform.position.x + 5;
            StartCoroutine(ChangeMovement(1));
        }
    }
    protected override void EnemyAttackReady()
    {
        if(isFireAttacking)
        {
            
            isFireAttacking = false;
            fireCol.enabled = false;
        }
        isAttacking = true;
        nextAttackTime = Time.time + 2f;
    }
    protected override void EnemyAttack()
    {
        if(isFireAttacking)
        {
            fireCol.enabled = true;
        }
        else
        {
            attackCol.enabled = true;
        }

    }
    protected override void EnemyAttackEnd()
    {
        attackCol.enabled = false;
        isAttacking = false;
        
    }

    protected void EnemyFireAttackReady()
    {
        attackCol.enabled = false;
        isFireAttacking = true;
        isAttacking = true;
        nextFireTime = Time.time + 4.3f;
        nextAttackTime = Time.time + 2f;
    }
    protected void EnemyFireAttackEnd()
    {
        fireCol.enabled = false;
        isAttacking = false;
        isFireAttacking = false;
    }
    
    public LayerMask playerLayer;
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (attackCol.enabled && (playerLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            PlayerCombat player = other.GetComponent<PlayerCombat>();
            if (player != null)
            {
                player.TakeDamage(gameObject.transform.position, enemyAttackP * 1.5f);
            }
            Debug.Log("TLQKF");
        }
        else if (fireCol.enabled && (playerLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            PlayerCombat player = other.GetComponent<PlayerCombat>();
            if (player != null)
            {
                player.TakeDamage(gameObject.transform.position, enemyAttackP * 3f);
            }
            Debug.Log("TLQKF2");
        }
    }

    public virtual void EnemySoundPlay2()
    {
        SoundManager.Instance.SFXPlay("Attack2", audioClip2);
    }
}
