using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParryBlock : MonoBehaviour
{
    [Header("选择当前场景Boss")]
    public BossType selectBossType; // 直接用外面的枚举

    [Header("盾反设置")]
    public float parryWindow = 0.2f;
    public float enemyStunTime = 1f;

    [Header("减伤设置")]
    public float blockDamageRate = 0.5f;

    [Header("状态")]
    public bool isBlock;
    public bool isBlocking;
    public bool isParryReady;
    private float parryTimer;

    void Update()
    {
        isBlock = Input.GetMouseButtonDown(1);
        isBlocking = Input.GetMouseButton(1);

        if (isBlock)
        {
            isParryReady = true;
            parryTimer = parryWindow;
        }

        if (isParryReady)
        {
            parryTimer -= Time.deltaTime;
            if (parryTimer <= 0)
                isParryReady = false;
        }
    }

    public float TakeDamage(float rawDamage)
    {
        if (isParryReady)
        {
            EnemyStun();
            return 0f;
        }

        if (isBlocking)
        {
            return rawDamage * blockDamageRate;
        }

        return rawDamage;
    }

    void EnemyStun()
    {
        switch (selectBossType)
        {
            case BossType.BossAi01:
                BossAi boss1 = FindObjectOfType<BossAi>();
                if (boss1 != null) boss1.SetStun(enemyStunTime);
                break;

            case BossType.BossAi02:
                BossAi02 boss2 = FindObjectOfType<BossAi02>();
                if (boss2 != null) boss2.SetStun(enemyStunTime);
                break;
        }
    }
}