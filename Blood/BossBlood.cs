using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBlood : MonoBehaviour
{
    [Header("血量设置")]
    public int maxHp = 100;
    public int currentHp;

    [Header("血条Transform")]
    public Transform hpBar;
    private float fullScaleX;
    // Start is called before the first frame update
    public Animator BossAnim;
    public BossType bossType;

    void Start()
    {
        currentHp = maxHp;

        fullScaleX = hpBar.localScale.x;
        UpdateHpBar();
    }
    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        var player = FindObjectOfType<HeroKnight>();
        TimeManager.instance.HitStop();
        if (player != null)
        {
            player.isHitThisAttack = true;
            AudioManager.instance.PlayPlayerHit();
        }
        currentHp = Mathf.Clamp(currentHp, 0, maxHp);
        UpdateHpBar();
        if (currentHp <= 0)
        {
            currentHp = 0;
            Die();
        }
    }

    // 血量变化 → X缩放同步减小
    void UpdateHpBar()
    {
        // 计算剩余血量百分比
        float hpPercent = (float)currentHp / maxHp;
        // 只改X，Y、Z保持不变
        hpBar.localScale = new Vector3(fullScaleX * hpPercent,
                                        hpBar.localScale.y,
                                        hpBar.localScale.z);
    }
    void Die()
    {
        BossAnim.SetTrigger("Death");
        DisableBossAI();

        Rigidbody2D rb = GetComponentInParent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero; // 清空现有速度
            rb.angularVelocity = 0;    // 清空旋转
            rb.bodyType = RigidbodyType2D.Kinematic; 
        }
        GameObject rightWall = GameObject.Find("Rightwall");
        if (rightWall != null)
        {
            BoxCollider2D wallCol = rightWall.GetComponent<BoxCollider2D>();
            if (wallCol != null)
            {
                wallCol.enabled = false;
            } 
        }
    }
    void DisableBossAI()
    {
        Transform parentTrans = transform.parent;
        GameObject bossObj = parentTrans.gameObject;
        if (bossObj == null) return;

        switch (bossType)
        {
            case BossType.BossAi01:
                BossAi ai1 = bossObj.GetComponent<BossAi>();
                if (ai1 != null) ai1.enabled = false;
                break;

            case BossType.BossAi02:
                BossAi02 ai2 = bossObj.GetComponent<BossAi02>();
                if (ai2 != null) ai2.enabled = false;
                break;
        }
    }
    // Update is called once per frame
    void Update()
    {
           
    }
}
