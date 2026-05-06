using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAi02 : MonoBehaviour
{
    [Header("移动参数")]
    [SerializeField] float m_speed = 3.5f;
    [SerializeField] float originalSpeed = 3.5f;

    private Animator m_animator;
    private Rigidbody2D m_body2d;
    private bool m_isDead = false;

    [Header("AI检测&攻击")]
    public Transform player;
    public float detectRange = 12f;
    public float attackRange = 2f;
    public float spellRange = 5f;
    public float attackRate = 3.0f;
    public float spellRate = 5.0f;

    private float attackTimer;
    private float spellTimer;
    public PlayerBlood playerBlood;
    public float flipDeadZone = 0.5f;

    private Vector3 originalScale;

    [Header("受伤设置")]
    public float hurtTime = 0.0f;
    private bool isHurt;

    public bool isStun;
    private float stunTimer;

    public BossAttack currentWeapon;
    private bool isAttackingOrCasting = true;
    public BossSpell bossSpell;
    //受击闪烁
    public Material whiteMat;       // 把你做的纯白材质拖进来
    private Material originMat;
    private SpriteRenderer sr;
    void Start()
    {
        m_animator = GetComponent<Animator>();
        m_body2d = GetComponent<Rigidbody2D>();

        attackTimer = attackRate;
        spellTimer = spellRate;
        originalScale = transform.localScale;

        sr=GetComponent<SpriteRenderer>();
        originMat = sr.material;
    }
    public void TakeDamage()
    {
        StartCoroutine(HitFlash());
    }

    IEnumerator HitFlash()
    {
        // 瞬间纯白
        sr.material = whiteMat;
        yield return new WaitForSecondsRealtime(0.08f);
        sr.material = originMat;
    }
    public void Hurt()
    {
        if (isHurt || m_isDead) return;
        TakeDamage();
        /*isHurt = true;*/
        /*m_animator.SetTrigger("Hurt");*/
        /*m_speed = 0;
        Invoke("HurtEnd", hurtTime);*/
    }

    internal void SetStun(float enemyStunTime)
    {
        if (m_isDead) return;

        isStun = true;
        stunTimer = enemyStunTime;
    }

  /*  void HurtEnd()
    {
        isHurt = false;
        m_speed = originalSpeed;
    }*/

    void Update()
    {
        if (m_isDead || player == null) return;

        if (isStun || isHurt)
        {
            m_body2d.velocity = Vector2.zero;
            if (isStun)
            {
                m_animator.SetTrigger("Hurt");
                stunTimer -= Time.deltaTime;
                if (stunTimer <= 0) isStun = false;
            }
            return;
        }
        float inputX = 0;
        if (!isAttackingOrCasting)
        {
            m_body2d.velocity = Vector2.zero;
            inputX = 0;
        }
        attackTimer += Time.deltaTime;
        if (attackTimer > attackRate) attackTimer = attackRate;
        spellTimer += Time.deltaTime;
        if (spellTimer > spellRate) spellTimer = spellRate;

        float distance = Vector2.Distance(transform.position, player.position);

        
        float dirX = player.position.x - transform.position.x;

        if (Mathf.Abs(dirX) > flipDeadZone && isAttackingOrCasting)
            inputX = dirX > 0 ? 1 : -1;

        if (distance >= detectRange) inputX = 0;

        if (playerBlood != null && playerBlood.currentHp > 0)
        {
            if (distance < spellRange && spellTimer >= spellRate)
            {
                isAttackingOrCasting = false;
                m_animator.SetTrigger("Cast");
                spellTimer = 0;
                attackTimer = 0;
              /*  bossSpell.OnAttackStart();*/


                Invoke("openSpellHitbox", 1f);
                Invoke("closeSpellHitbox", 2f);
            }
        }

        if (playerBlood != null && playerBlood.currentHp > 0)
        {
            if (distance <= attackRange && attackTimer >= attackRate)
            {
                inputX = 0;
                m_animator.SetTrigger("Attack");
                attackTimer = 0;
                isAttackingOrCasting = false;

                if (currentWeapon != null)
                {
                    Invoke("OpenWeaponHitbox", 0.6f);
                    Invoke("CloseWeaponHitbox", 1.2f);
                }
            }
        }

        if (inputX != 0 && isAttackingOrCasting)
        {
            float scaleX = Mathf.Abs(originalScale.x);
            transform.localScale = new Vector3(inputX < 0 ? scaleX : -scaleX, originalScale.y, originalScale.z);
        }

            m_body2d.velocity = new Vector2(inputX * m_speed, m_body2d.velocity.y);
        if (isAttackingOrCasting && Mathf.Abs(inputX) > 0.01f)
            m_animator.SetInteger("AnimState", 2);
        else
            m_animator.SetInteger("AnimState", 0);
    }

    IEnumerator FollowPlayerWithRigidbody(Rigidbody2D spellRb, GameObject newSpell, float duration)
    {
        float timer = 0;
        while (timer < duration && player != null && newSpell != null)
        {
            Vector3 targetPos = player.position;
            targetPos.y += 1.2f;
            spellRb.MovePosition(targetPos);
            timer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }

    void OpenWeaponHitbox()
    {
        if (currentWeapon != null) currentWeapon.OpenHitbox();
    }

    void CloseWeaponHitbox()
    {
        if (currentWeapon != null) currentWeapon.CloseHitbox();
        m_speed = originalSpeed;
        isAttackingOrCasting = true;
    }
    void openSpellHitbox()
    {
        if (bossSpell != null) bossSpell.OnAttackStart();
    }

    void closeSpellHitbox()
    {
        if (bossSpell != null) bossSpell.OnAttackEnd();
        m_speed = originalSpeed;
        isAttackingOrCasting = true;
    }


    void speedResume()
    {
        m_speed = originalSpeed;
    }
}