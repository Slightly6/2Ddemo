using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 顿帧函数
    public void HitStop(float slowScale = 0.05f, float duration = 0.2f)
    {
        StopAllCoroutines();
        StartCoroutine(HitStopCoroutine(slowScale, duration));
    }

    IEnumerator HitStopCoroutine(float slowScale, float duration)
    {
        // 放慢时间
        Time.timeScale = slowScale;
        // 用真实时间等待，不受timeScale影响
        yield return new WaitForSecondsRealtime(duration);
        // 恢复正常
        Time.timeScale = 1f;
    }
}