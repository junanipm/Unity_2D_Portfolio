using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerCombat : MonoBehaviour
{

    public Animator anim;
 
        [field: SerializeField] public float playerMaxHP { get; private set; } = 100;
    [field: SerializeField] public float playerMaxST { get; private set; } = 50;
    [field: SerializeField] public float attackPower { get; private set; } = 10;

    [SerializeField] private float _currentHP;
    [SerializeField] private float _currentST;

    // 값이 바뀌면 UI에 알린다
    public event System.Action HPChanged;
    public event System.Action STChanged;

    public float currentHP
    {
        get => _currentHP;
        private set
        {
            if (_currentHP == value) return;
            _currentHP = value;
            HPChanged?.Invoke();
        }
    }

    public float currentST
    {
        get => _currentST;
        private set
        {
            if (_currentST == value) return;
            _currentST = value;
            STChanged?.Invoke();
        }
    }
    
    public float stPerSec = 5;
    [SerializeField] private float skillStaminaCost = 20f;


    public bool isAttackBuffered { get; private set; }

    public bool isAttacking;
    private bool comboEnable;
    private bool comboExist;
    public bool isDied { get; private set; }
    public bool isDamaged { get; private set; }
    private int attackCount;
    public RangeCheck rangeCheck;
    public P_SkillRangeCheck skillRangeCheck;


    [Header("파랑이용")]
    public PooledObject strikeEffect;
    public PooledObject slashEffect;
    public bool isSkillUsing;

    [Header("원거리용")]
    public Projectile arrowPrefab;
    public Transform firePoint;
    public GameObject y_SkillPrefab;
    public GameObject y_SkillAnimObject;

    [Header("보라용")]
    public bool isCharging => purpleMode.IsCharging;
    public GameObject purpleEffect;
    public PooledObject smashHitEffect; 


    Rigidbody2D rigid;
    SpriteRenderer spriteRenderer;
    PlayerController playerController;

    Animator animator;
    AnimatorConverter animConverter;
    public CameraController cameraController;
    private SkillCoolManager skillCoolManager;
    private Dictionary<PlayerState, CombatMode> modes;
    private YellowMode yellowMode;
    private PurpleMode purpleMode;
    private CombatMode CurrentMode => modes[animConverter.currentState];

    public GameObject healEffect;

    [Header("기타")]
    public bool isKnockedBack { get; private set; } = false;

    private float knockbackTime = 0.2f;
    [SerializeField]
    private float graceTime = 0.7f;
    public float originalGravity = 8;
    public AudioClip blueSkillHit;
    public AudioClip y_s;
    public AudioClip healClip;
    private const float PotionHealAmount = 40f;
    
    void Awake()
    {
        skillCoolManager = GetComponent<SkillCoolManager>();
        
        yellowMode = new YellowMode(this);
        purpleMode = new PurpleMode(this);
        modes = new Dictionary<PlayerState, CombatMode>
        {
            { PlayerState.White, new WhiteMode(this) },
            { PlayerState.Blue, new BlueMode(this) },
            { PlayerState.Yellow, yellowMode },
            { PlayerState.Purple, purpleMode }
        };
        
    }

    private void Start()
    {
        anim = GetComponent<Animator>();
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerController = GetComponent<PlayerController>();
        rangeCheck = GetComponentInChildren<RangeCheck>();
        skillRangeCheck = GetComponentInChildren<P_SkillRangeCheck>();
        animator = GetComponent<Animator>();
        animConverter = GetComponent<AnimatorConverter>();
        cameraController = GameObject.Find("Virtual Camera").GetComponent<CameraController>();

        attackCount = 0;

        isAttacking = false;
        isAttackBuffered = false;
        animator.SetInteger("CurrentMode", (int)animConverter.currentState);

        isDied = false;
    }

    void Update()
    {
        if (isDied || playerController.IsPaused || GameManager.Instance.isPaused) return;

        if (Input.GetKeyDown(KeyCode.Mouse0)) CurrentMode.OnAttackPressed();
        if (Input.GetKeyUp(KeyCode.Mouse0)) CurrentMode.OnAttackReleased();
        if (Input.GetKeyDown(KeyCode.Mouse1)) CurrentMode.OnSkillPressed();
        if (Input.GetKeyUp(KeyCode.Mouse1)) CurrentMode.OnSkillReleased();
        if (Input.GetKeyDown(KeyCode.R)) DrinkPotion();

        StaminaRecovry();
    }

    public void SetLayer()
    {
        if (playerController.isDashing || isDamaged || isDied)
        {
            gameObject.layer = 9;
        }
        else
        {
            gameObject.layer = 7;
        }
    }

    void SetAlpha()
    {
        if (isDamaged)
        {
            StartCoroutine(AlphaBlinking());
        }
        else
        {
            spriteRenderer.material.SetFloat("_Alpha", 1f);
        }
    }
    IEnumerator AlphaBlinking()
    {
        float damagedTime = knockbackTime + graceTime;
        float blinkDuration = damagedTime;
        float blinkSpeed = 2.5f;

        float elapsed = 0;

        while (elapsed < damagedTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.PingPong(elapsed * blinkSpeed, 1f);
            float alpha = Mathf.Lerp(0.2f, 0.8f, t);

            spriteRenderer.material.SetFloat("_Alpha", alpha);

            yield return null;
        }
    }

    void AttackEnemies()
    {
        float damage = attackPower * CurrentMode.AttackMultiplier;
        PooledObject effect = CurrentMode.HitEffect;

        rangeCheck.ForEachTarget(target => HitUtility.Hit(target, new DamageInfo(damage, 3f, transform.position), effect));
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.tag == "Trap" && !playerController.isDashing && !isDied)
        {
            TakeDamage(collision.transform.position, 10);
        }
        else if (collision.gameObject.tag == "BossAttack" && !playerController.isDashing && !isDied)
        {
            BossEffect bossEffect = collision.gameObject.GetComponent<BossEffect>();
            TakeDamage(collision.transform.position, bossEffect.damage);

        }

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "EnemyAttack" && !playerController.isDashing && !isDied)
        {
            
            Enemy enemy = other.gameObject.GetComponentInParent<Enemy>();
            if(enemy != null) TakeDamage(other.transform.position, enemy.enemyAttackP);
            
        }
    }




    public void TakeDamage(Vector2 targetPos, float damage)
    {
        bool isSuperArmor = CurrentMode.HasSuperArmor;

        isDamaged = true;
        currentHP -= damage;


        if (currentHP > 0)
        {
            if (!isSuperArmor)
            {
                anim.SetTrigger("isDamaged");
            }

        }
        else if (currentHP <= 0 && !isDied)
        {
            anim.SetTrigger("Die");
            isDied = true;
            gameObject.layer = 9;

            if (isCharging) purpleMode.EndSkill();

            playerController.PlayerDie();
        }
        if (!isSuperArmor && !isDied)
        {
            int dirc = transform.position.x - targetPos.x > 0 ? 1 : -1;
 
            rigid.linearVelocity = Vector2.zero;

            isKnockedBack = true;
            StartCoroutine(KnockBack(dirc));
                          cameraController.StopShake();
        }
        else
        {
            StartCoroutine(PurpleStateDamageEffect());
        }   
        

        
    }

    IEnumerator KnockBack(int dirc)
    {
        SetLayer();
        SetAlpha();
 
        rigid.linearVelocity = Vector2.zero;

        rigid.linearVelocity = new Vector2(dirc * 1.5f, 2);

        yield return new WaitForSeconds(knockbackTime);

        isKnockedBack = false;
        isDamaged = false;
        isAttacking = false;
        isSkillUsing = false;

        yield return new WaitForSeconds(graceTime);
        isDamaged = false;
        if (isAttacking) isAttacking = false;
 
        SetAlpha();
        SetLayer();
    }
    IEnumerator PurpleStateDamageEffect()
    {
        SetLayer();
        SetAlpha();

        yield return new WaitForSeconds(knockbackTime);
        isDamaged = false;
        yield return new WaitForSeconds(graceTime);
        isDamaged = false;
        SetAlpha();
        SetLayer();
    }

    void StaminaRecovry()
    {
        currentST = Mathf.Min(currentST + Time.deltaTime * stPerSec, playerMaxST);
    }

    void AttackDash()
    {
 
        rigid.linearVelocityX = playerController.lastMoveDirc * 4.5f;
    }
    void ComboEnable()
    {
        
        comboEnable = true;

    }
    void ComboDisable()
    {
        comboEnable = false;
    }
    void ComboExist()
    {
        if (comboExist == false) return;
        comboExist = false;

        attackCount++;
        animator.SetTrigger("Attack");
    }

    void ComboExistWait()
    {
        StartCoroutine(ComboWaitTime());
    }
    IEnumerator ComboWaitTime()
    {
        isAttackBuffered = true;
        yield return Wait.Seconds(CurrentMode.ComboWaitTime);
        isAttackBuffered = false;

    }
    
    public bool CanUseSkill(PlayerState state)
    {
        return !isDamaged
            && !playerController.isDashing
            && !isAttacking
            && currentST >= skillStaminaCost
            && skillCoolManager.CanUseSkill(state);
    }

    // 쓸 수 있으면 스태미나를 쓰고 쿨타임을 시작한다
    public bool TryUseSkill(PlayerState state)
    {
        if (!CanUseSkill(state)) return false;

        currentST -= skillStaminaCost;
        skillCoolManager.StartCooldown(state);
        return true;
    }
    public void SetStats(float maxHP, float maxST, float attack)
    {
        playerMaxHP = maxHP;
        playerMaxST = maxST;
        attackPower = attack;

        // 최대치가 바뀌면 바의 길이도 바뀐다
        HPChanged?.Invoke();
        STChanged?.Invoke();
    }
    public void LoadStats(float maxHP, float maxST, float hp, float st, float attack)
    {
        SetStats(maxHP, maxST, attack);
        currentHP = hp;
        currentST = st;
    }

    public void Heal(float amount)
    {
        currentHP = Mathf.Min(currentHP + amount, playerMaxHP);
    }

    public void RestoreAll()
    {
        currentHP = playerMaxHP;
        currentST = playerMaxST;
    }

    // 스태미나가 충분하면 쓰고 true, 부족하면 그대로 두고 false
    public bool TryUseStamina(float amount)
    {
        if (currentST < amount) return false;

        currentST -= amount;
        return true;
    }

    // 애니메이션 이벤트가 이름으로 부르는 함수들. 이름을 바꾸거나 지우면 안 된다
    void RangeAttack() => yellowMode.ShootArrow();
    public void YellowSkill() => yellowMode.LaunchArrowRain();
    void PurpleSkillEnd() => purpleMode.EndSkill();
    void PurpleEffectToggle(int i) => purpleEffect.SetActive(i == 0);

    void PurpleSkill() { }
    void SkillDamagePerTime(int value) { }

    public void AttackBool(int value)
    {

        isAttacking = value == 0 ? true : false;

    }

    public void SkillBool(int value)
    {

        isSkillUsing = value == 0 ? true : false;

    }
    public void ShakeCam(float a)
    {
        cameraController.ShakeCamera(a, 1f);
    }
    public void StopShake()
    {
        cameraController.StopShake();
    }
    public void healEffectActive()
    {
        GameObject healEff = Instantiate(healEffect, gameObject.transform);
        Destroy(healEff, 1f);
    }
    private void DrinkPotion()
    {
        if (currentHP <= 0 || currentHP >= playerMaxHP) return;
        if (!GameManager.Instance.Potions.TryUse()) return;

        SoundManager.Instance.SFXPlay("Heal", healClip);
        healEffectActive();
        Heal(PotionHealAmount);
    }
}
