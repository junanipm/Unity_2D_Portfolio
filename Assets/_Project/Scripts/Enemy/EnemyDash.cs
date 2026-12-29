using System.Collections;
using UnityEngine;

public class EnemyDash : Enemy
{
    private bool isDashing;
    private bool isDashAble = true;
    private int nextMove;

    protected override bool CanMove => base.CanMove && !isDashing;
    protected override bool HasRunAndHitAnimation => false;

    // 늑대는 추적과 낭떠러지 확인 없이 정해진 구간만 오간다
    protected override void FixedUpdate()
    {
        if (!CanMove) return;

        MovementChange();
        Move();
    }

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
}
