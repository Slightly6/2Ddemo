using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossBlood02 : MonoBehaviour
{
    [Header("血量设置")]
    public int maxHp;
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
            // 直接播放打中声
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
    void UpdateHpBar()
    {
        float hpPercent = (float)currentHp / maxHp;
        hpBar.localScale = new Vector3(fullScaleX * hpPercent,
                                        hpBar.localScale.y,
                                        hpBar.localScale.z);
    }
    void Die()
    {
        BossAnim.SetTrigger("Death");
        DisableBossAI();
        GameObject bossObj = transform.parent.gameObject;  
        Rigidbody2D rb = bossObj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }
        GameObject rightWall = GameObject.Find("Rightwall");
        if (rightWall != null)
        {
            BoxCollider2D wallCol = rightWall.GetComponent<BoxCollider2D>();
            if (wallCol != null) wallCol.enabled = false;
        }
        StartCoroutine(WaitAndDestroy(bossObj));
    }
    IEnumerator WaitAndDestroy(GameObject bossObj)
    {
        // 等待一帧，让过渡完成
        yield return null;

        // 确认已经进入 Death 状态
        while (!BossAnim.GetCurrentAnimatorStateInfo(0).IsName("Death"))
        {
            yield return null;
        }
        // 获取死亡动画单次时长
        float deathLength = BossAnim.GetCurrentAnimatorStateInfo(0).length;

        // 等待动画完整播放一次
        yield return new WaitForSeconds(deathLength - 0.1f);
        Destroy(bossObj);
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
