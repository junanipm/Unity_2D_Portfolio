using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyDash : Enemy
{
    bool isDashing;
    bool isDashAble;
    protected override void Awake()
    {
        base.Awake();
        isDashing = false;
        isDashAble = true;
    }
    protected override void Start()
    {
        playerCombat = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
        animator.SetBool("isMoving", true);
        attackCol.enabled = false;
    }
    protected override bool CanMove => base.CanMove && !isDashing;

    // 늑대는 추적과 낭떠러지 확인 없이 정해진 구간만 오간다
    protected override void FixedUpdate()
    {
        if (!CanMove) return;

        MovementChange();
        Move();
    }

    // 걷는 동작은 ChangeMovement가 켜고 끈다
    protected override void SetMoveAnimation(bool chasing, bool moving) { }

    public override void OnFindTargetInRange(GameObject gameObject)
    {
        if(isDashAble && !enemyDead)
        {
            isDashing = true;
            animator.SetTrigger("EAttack");

            if(transform.position.x < gameObject.transform.position.x )
            {
                nextMove = 1;
                transform.localScale = new Vector3(-1,1,1);
            }
            else
            {
                nextMove = -1;
                transform.localScale = new Vector3(1,1,1);
            }
        
            StartCoroutine(EnemyDashControl()); 
            StartCoroutine(EnemyDashCoolDown());  
        }

    }
    IEnumerator EnemyDashControl() 
    {
        yield return Wait.Seconds(0.5f);
        attackCol.enabled = true;
        rigid.linearVelocity = new Vector2(nextMove * 20f, rigid.linearVelocity.y);
        yield return Wait.Seconds(0.3f);
        attackCol.enabled = false;
        rigid.linearVelocity = Vector2.zero;
        firstPoint.x = transform.position.x -5;
        secondPoint.x = transform.position.x + 5;
        isDashing = false;
    }
    IEnumerator EnemyDashCoolDown() 
    {
        isDashAble = false;
        yield return Wait.Seconds(5f);
        isDashAble = true;
    }
    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            
            if(attackCol.enabled && other.CompareTag("Player"))
            {
                PlayerCombat player = other.GetComponent<PlayerCombat>();
                if(player != null)
                {
                    player.TakeDamage(gameObject.transform.position, enemyAttackP*2);
                }
                Debug.Log("TLQKF");
            }
        }
    }

    
}
