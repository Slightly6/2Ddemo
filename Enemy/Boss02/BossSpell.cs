using UnityEngine;

public class BossSpell : MonoBehaviour
{
    [Header("伤害设置")]
    public float spellDamage = 25f;
    private float b = 0.0f;
    [Header("组件引用")]
    public Animator attackAnimator;
    public Collider2D hitCollider;
    public SpriteRenderer effectSprite;

    private Transform player;
    private Transform Boss;
    private bool isAttacking = false; // 是否正在攻击

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        Boss = GameObject.FindGameObjectWithTag("Enemy")?.transform;
        hitCollider.enabled = false;
        effectSprite.enabled = false;
    }

    void Update()
    {
        if (Boss == null) return;
        if (player == null) return;
        // ===== 关键：只有非攻击状态才跟随玩家 =====
        if (!isAttacking)
        {
            transform.position = new Vector3(
                player.position.x,
                -2.97f + 14f,
                transform.position.z
            );
        }
        // 攻击状态：保持在原地，不跟随
    }

    // ===== 动画事件：Boss抬手时调用 =====
    public void OnAttackStart()
    {
        isAttacking = true; // 停止跟随
        
        effectSprite.enabled = true;
        attackAnimator.SetTrigger("PlaySpell"); // 播放攻击动画
        Invoke("Open",0.5f);
    }

    // ===== 动画事件：攻击结束时调用 =====
    public void OnAttackEnd()
    {
        hitCollider.enabled = false;
        effectSprite.enabled = false;
        attackAnimator.SetTrigger("StopSpell");
        isAttacking = false; // 销毁技能
    }
    void Open()
    {
        hitCollider.enabled = true;
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 攻击到玩家时
            ParryBlock parry = other.GetComponent<ParryBlock>();
            PlayerBlood PlayerHp = FindObjectOfType<PlayerBlood>();
            if (PlayerHp == null) return;
            if (PlayerHp != null && !Input.GetMouseButton(1))
            {
                b = spellDamage;
            }
            else
            {
                b = parry.TakeDamage(spellDamage);

            }
            PlayerHp.TakeDamage(b);
        }
    }
}