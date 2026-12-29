using UnityEngine;

public class ArcherEnemy : Enemy
{
    private const float walkToTargetSpeed = 1f;

    [SerializeField] private float attackRange = 7f;
    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float attackCooldown = 3f;
    public int enemyType = 0;

    private bool playerInRange;

    protected override float HurtTime => 0.4f;
    protected override bool HasRunAndHitAnimation => false;

    // 사거리에 들어오면 멈춰 서서 쏜다
    protected override float ChaseSpeed => playerInRange ? 0f : walkToTargetSpeed;

    protected override void Start()
    {
        animator.SetBool("isMoving", false);
    }

    protected override void Update()
    {
        if (enemyDead || hasAttacked || traceTarget == null) return;

        float distX = Mathf.Abs(rigid.position.x - traceTarget.transform.position.x);
        float distY = Mathf.Abs(rigid.position.y - traceTarget.transform.position.y);
        if (distX > attackRange || distY > 1f) return;

        playerInRange = true;
        nextAttackTime = Time.time + attackCooldown;
        animator.SetBool("isMoving", false);
        animator.SetTrigger("EnemyAttack");
    }

    // 쫓는 동안에는 걷는 동작을 쓰지 않는다
    protected override void SetMoveAnimation(bool chasing, bool moving)
    {
        animator.SetBool("isMoving", !chasing && moving);
    }

    // 궁수는 높이가 달라도 플레이어를 발견한다
    public override void OnFindTargetInRange(GameObject target)
    {
        if (isTracing || target.GetComponent<PlayerCombat>() == null) return;

        isTracing = true;
        traceTarget = target;
    }

    public override void OnTargetLost()
    {
        base.OnTargetLost();
        playerInRange = false;
    }

    // 애니메이션 이벤트: 화살 발사
    void MeleeAttack()
    {
        float fireDifference;
        if (enemyType == 0)
        {
            fireDifference = 0.2f;
        }
        else
        {
            fireDifference = 0;
        }
        Vector3 realFirePoint =new Vector3 (firePoint.position.x, firePoint.position.y -fireDifference, firePoint.position.z);
        GameObject arrow = Instantiate(arrowPrefab, realFirePoint, transform.rotation);
        arrow.GetComponent<EnemyProjectile>().Init(1.5f*enemyAttackP, -1*gameObject.transform.localScale.x*firePoint.right);
    }

}