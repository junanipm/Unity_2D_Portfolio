using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class ArcherEnemy : Enemy
{
    [SerializeField] private float attackRange = 7f; 

    [SerializeField] private GameObject arrowPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float arrowSpeed = 10f;
    [SerializeField] private float attackCooldown = 3f;
    private const float walkToTargetSpeed = 1f;
    public int enemyType = 0;
    private bool playerInRange;
    private bool isReloading;
    private int enemydirection;
    protected override void Awake()
    {
        base.Awake();
        playerInRange = false;
    }
    protected override void Start()
    {
        playerCombat = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>();
        animator.SetBool("isMoving", false);
    }
    protected override void Update()
    {
        if(enemyDead) return;
        if(!hasAttacked && traceTarget != null)
        {
            float absDist = Mathf.Abs(rigid.position.x - traceTarget.transform.position.x);
            float distY = Mathf.Abs(rigid.position.y - traceTarget.transform.position.y);


            if (absDist <= attackRange && !isReloading && distY <= 1f)
            {
                Debug.Log("▶▶ 공격 조건 충족, 트리거 발동");
                playerInRange = true;
                StartCoroutine(ArcherAttack());
                Debug.Log("DSDAD");
            }
        }

    }
    // 사거리에 들어오면 멈춰 서서 쏜다
    protected override float ChaseSpeed => playerInRange ? 0f : walkToTargetSpeed;

    // 궁수는 달리는 동작이 없다
    protected override void SetMoveAnimation(bool chasing, bool moving)
    {
        animator.SetBool("isMoving", !chasing && moving);
    }

    protected override IEnumerator ChangeMovement(int wayPoint)
    {
        Debug.Log("sss");
        isChanging = true;
        movementFlag = 0;
        animator.SetBool("isMoving", false);
        yield return Wait.Seconds(2f);
        isChanging = false;
        yield return Wait.Seconds(0.5f);
        movementFlag = wayPoint;
        if(playerInRange)
        {
            animator.SetBool("isMoving", false);
            Debug.Log("이건또왜됨");
        }
            
        else if(!playerInRange)
        {
            animator.SetBool("isMoving", true);
            Debug.Log("이거왜안됨");
        }
            
    
    }


    protected IEnumerator ArcherAttack()
    {
        animator.SetBool("isMoving", false);

        animator.SetTrigger("EnemyAttack");
        isReloading = true;
        
        yield return new WaitForSeconds(attackCooldown);
        isReloading = false;
    }
    public override void OnTargetLost()
    {
        if (isTracing)
        {
            Debug.Log("lost");
            isTracing = false;
            traceTarget = null;
            playerInRange = false;
            animator.SetBool("isMoving", true);
            firstPoint.x = transform.position.x - 5;
            secondPoint.x = transform.position.x + 5;
            StartCoroutine(ChangeMovement(1));
        }
    }

    protected override float HurtTime => 0.4f;
    public override void OnFindTargetInRange(GameObject gameObject)
    {
        var player = gameObject.GetComponent<PlayerCombat>();
        if(player != null)
        {
            if(!isTracing)
            {
                isTracing = true;
                
                traceTarget = gameObject;
                
                if(!playerInRange)
                {
                    animator.SetBool("isMoving", true);
                }
                
                if(transform.position.x < gameObject.transform.position.x )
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