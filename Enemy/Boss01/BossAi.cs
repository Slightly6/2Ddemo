using UnityEngine; 
using System.Collections; 

public class BossAi : MonoBehaviour 
{ 
    [Header("移动跳跃参数")] 
    [SerializeField] float m_speed = 3.5f; // Boss 走路速度
    [SerializeField] float originalSpeed = 3.5f; // 原始走路速度（受伤/结束后恢复速度用）
    [SerializeField] float m_jumpForce = 8f;     // 跳跃向上力度
    private bool isJumpingFall = false;             // 是否允许 Boss 跳跃扑人

    private Animator m_animator; 
    private Rigidbody2D m_body2d; 
    private Sensor_Bandit m_groundSensor; 
    private bool m_combatIdle = true; 
    public bool m_isDead = false; 
    private bool m_grounded=true; 

    [Header("AI检测&攻击")] 
    public Transform player; 
    public float detectRange = 12f; 
    public float attackRange = 2f; 
    public float jumpRange = 10f; 
    public float attackRate = 3.0f; 

    public float jumpInterval = 8f; 
    private float jumpTimer; 
    public PlayerBlood playerBlood; 
    public float flipDeadZone = 0.35f; 

    private float attackTimer; 
    private Vector3 originalScale; 

    [Header("出伤时间")] 
    public float AttackDuration = 1.0f; 

    [Header("受伤后摇")] 
    public float hurtTime = 0.4f; 
    private bool isHurt; 

    public bool isStun; 
    private float stunTimer; 

    public BossAttack currentWeapon; 
    private bool isAttackingOrJumping = true;
    private float landDelayTimer;  // 落地延迟计时器

    public Material writeMat;
    private Material originMat;
    private SpriteRenderer sr;

    void Start() 
    { 
        m_animator = GetComponent<Animator>(); 
        m_body2d = GetComponent<Rigidbody2D>(); 
        m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_Bandit>(); 
        attackTimer = attackRate; 
        originalScale = transform.localScale; 
        jumpTimer = jumpInterval;
        //受击闪烁
        sr = GetComponent<SpriteRenderer>();
        originMat = sr.material;
    }
    public void TakeDamage()
    {
        StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        sr.material = writeMat;
        yield return new WaitForSecondsRealtime(0.08f);
        sr.material = originMat;
    }
    public void Hurt() 
    { 
        if (isHurt || m_isDead) return;
        TakeDamage();
        /*       isHurt = true; 
               m_animator.SetTrigger("Hurt"); 
               m_speed = 0; 
               Invoke("HurtEnd", hurtTime); */
    } 

    internal void SetStun(float enemyStunTime) 
    { 
        if (m_isDead) return; 
        m_animator.SetTrigger("Hurt"); 
        isStun = true; 
        stunTimer = enemyStunTime; 
    } 

    void HurtEnd() 
    { 
        isHurt = false; 
        m_speed = originalSpeed; 
    } 

    void Update() 
    { 
        if (m_isDead || player == null) return; 

        if (isStun) 
        { 
            stunTimer -= Time.deltaTime; 
            if (stunTimer <= 0) 
                isStun = false; 
            m_body2d.velocity = Vector2.zero; 
            return; 
        }
        if (isJumpingFall)
        {
            // 检测Boss周围是否有玩家
            Collider2D playerCollider = Physics2D.OverlapCircle(
                transform.position,    // 检测中心
                0.8f,                 // 检测半径
                LayerMask.GetMask("Layer 1") // 只检测玩家层
            );
            if (playerCollider != null)
            {
                Debug.Log("Boss在空中碰到玩家！");
                playerBlood?.TakeDamage(25);
                isJumpingFall = false;
            }
        }

        m_grounded = m_groundSensor.State(); 
        m_animator.SetBool("Grounded", m_grounded); 

        attackTimer += Time.deltaTime; 
        if (attackTimer > attackRate) 
            attackTimer = attackRate; 

        jumpTimer -= Time.deltaTime; 

        float distance = Vector2.Distance(transform.position, player.position); 
        float inputX = 0; 
        float dirX = player.position.x - transform.position.x; 

        if (Mathf.Abs(dirX) > flipDeadZone) 
        { 
            inputX = dirX > 0 ? 1 : -1; 
        } 

        if (distance > detectRange) 
        { 
            inputX = 0; 
        }
        if (m_grounded && jumpTimer <= 0 && distance < detectRange) 
        {
            isAttackingOrJumping = false; 
            jumpTimer = jumpInterval; // 重置冷却
            float jumpTime = 0.8f; 
            
            float horizontalSpeed = (dirX) / jumpTime;        
            float verticalSpeed = m_jumpForce;
            isJumpingFall = true;

            landDelayTimer = 0.8f;
            m_animator.SetTrigger("Jump"); 
            m_grounded = false; 
            m_animator.SetBool("Grounded", m_grounded); 

            m_body2d.velocity = new Vector2(horizontalSpeed, verticalSpeed); 
            m_groundSensor.Disable(0.2f); 
            Invoke("UnBusy", 1.2f); 
        }
        // 近距离普攻 
        if (playerBlood.currentHp > 0) 
        { 
            if (m_grounded&&distance <= attackRange && attackTimer >= attackRate) 
            { 
                inputX = 0; 
                m_animator.ResetTrigger("Attack"); 
                m_animator.SetTrigger("Attack"); 
                attackTimer = 0; 
                m_speed = 0;
                isAttackingOrJumping = false; 

                if (currentWeapon != null) 
                { 
                    Invoke("OpenWeaponHitbox", AttackDuration); 
                    Invoke("CloseWeaponHitbox", AttackDuration + 0.2f); 
                } 
            } 
        } 

        if (inputX != 0&&isAttackingOrJumping) 
        { 
            float scaleX = Mathf.Abs(originalScale.x); 
            transform.localScale = new Vector3(inputX < 0 ? scaleX : -scaleX, originalScale.y, originalScale.z); 
        } 

        m_body2d.velocity = new Vector2(inputX * m_speed, m_body2d.velocity.y); 

        if (Mathf.Abs(inputX) > 0.01f) 
            m_animator.SetInteger("AnimState", 2); 
        else if (m_combatIdle) 
            m_animator.SetInteger("AnimState", 1); 
        else 
            m_animator.SetInteger("AnimState", 0);

        if (m_grounded)
        {
            landDelayTimer -= Time.deltaTime;
            if (landDelayTimer <= 0)
            {
                isJumpingFall = false;  // 延迟后再重置
            }
        }
    }
/*    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(isJumpingFall);
        // 只有跳跃状态下才造成伤害
        if (isJumpingFall && other.CompareTag("Player"))
        {
            Debug.Log("Boss跳起来砸到玩家！");
            if (playerBlood != null)
            {
                playerBlood.TakeDamage(25); 
            }

            isJumpingFall = false;
        }
    }*/
    void UnBusy()
    {
        isAttackingOrJumping = true;
        m_speed = originalSpeed;
    }

    void OpenWeaponHitbox() 
    { 
        if (currentWeapon != null) 
            currentWeapon.OpenHitbox(); 
    } 

    void CloseWeaponHitbox() 
    { 
        if (currentWeapon != null) 
        { 
            currentWeapon.CloseHitbox(); 
            m_speed = originalSpeed;
            isAttackingOrJumping = true; 
        } 
    } 
}