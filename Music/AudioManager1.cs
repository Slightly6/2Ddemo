using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("玩家攻击音效")]
    public AudioClip playerAttack;

    [Header("攻击命中音效")]
    public AudioClip playerHit;    // 打中敌人的音效

    [Header("Boss攻击音效")]
    public AudioClip bossAttack;

    private AudioSource soundSource;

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

        soundSource = gameObject.AddComponent<AudioSource>();


        // 音效设置
        soundSource.volume = 1f;
    }

    void Start()
    {
    }

    // 播放背景音乐

    // 播放玩家攻击音效
    public void PlayPlayerAttack()
    {
        if (playerAttack == null) return;
        soundSource.PlayOneShot(playerAttack);
        Debug.Log("▶️ 玩家攻击音效");
    }

    // 玩家命中音效
    public void PlayPlayerHit()
    {
        if (playerHit == null) return;
        soundSource.PlayOneShot(playerHit);
        Debug.Log("▶️ 玩家命中音效");
    }

    // 播放Boss攻击音效
    public void PlayBossAttack()
    {
        if (bossAttack == null) return;
        soundSource.PlayOneShot(bossAttack);
        Debug.Log("▶️ Boss攻击音效");
    }
}
