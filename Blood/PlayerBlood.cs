using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PlayerBlood : MonoBehaviour
{
    [Header("血量设置")]
    public float maxHp = 100f;
    public float currentHp;

    [Header("血条Transform")]
    public Transform hpBar;
    private float fullScaleX;
    private float startX;
    public Animator PlayerAnim;
    public HeroKnight player;
    public Image panel;
    void Start()
    {
        currentHp = maxHp;
        startX = hpBar.position.x;
        fullScaleX = hpBar.localScale.x;

        UpdateHpBar();
    }
    public void TakeDamage(float damage)
    {
        if (damage > 0)
        {
            currentHp -= damage;
            player.GetComponent<Animator>().SetTrigger("Hurt");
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
        // 计算剩余血量百分比
        float hpPercent = (float)currentHp / maxHp;
        // 只改X，Y、Z保持不变
        hpBar.localScale = new Vector3(fullScaleX * hpPercent,
                                        hpBar.localScale.y,
                                        hpBar.localScale.z);

    }
    void Die()
{
    PlayerAnim.SetTrigger("Death");
        if (currentHp <= 0)
        {
            Debug.Log("没到这");
            StartCoroutine(FadeInPanel());
        }
        // 禁用玩家控制
        HeroKnight playerCtrl = FindObjectOfType<HeroKnight>();
    if (playerCtrl != null)
        playerCtrl.enabled = false;

    Rigidbody2D rb = FindObjectOfType<Rigidbody2D>();
    if (rb != null)
    {
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0;
            // 设为静态，完全不动、不参与物理碰撞
        rb.bodyType = RigidbodyType2D.Kinematic;
        }

    // 彻底禁用脚本，再也不会扣血、触发任何逻辑
    this.enabled = false;
}
    IEnumerator FadeInPanel()
    {
        // 开局先隐藏面板、完全透明
        panel.gameObject.SetActive(true);
        Color panelColor = panel.color;
        panelColor.a = 0f;
        panel.color = panelColor;

        // 慢慢从0→1 透明度
        while (panel.color.a < 1f)
        {
            panelColor.a += 0.01f; // 数值越小，渐变越慢越丝滑
            panel.color = panelColor;
            yield return new WaitForSeconds(0.02f); // 稳定帧间隔，过渡自然
        }

        // 渐变结束，保证完全黑屏
        panelColor.a = 1f;
        panel.color = panelColor;
    }
}
