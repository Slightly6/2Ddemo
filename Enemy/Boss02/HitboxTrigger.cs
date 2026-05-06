using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitboxTrigger : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // 向上找父物体上的 BossSpell 脚本，调用它的方法
        var bossSpell = GetComponentInParent<BossSpell>();
        if (bossSpell != null)
        {
            bossSpell.OnTriggerEnter2D(other);
        }
    }
}