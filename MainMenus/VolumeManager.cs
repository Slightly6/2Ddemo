using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    public static VolumeManager instance;
    public Slider volumeSlider;

    [Header("音量设置")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    public AudioMixer audioMixer;
    public Image iconImage;          // 你的声音图标Image组件
    public Sprite volumeOnSprite;    // 正常音量的喇叭图标
    public Sprite volumeOffSprite;   // 静音图标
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

        masterVolume = PlayerPrefs.GetFloat("loudness", 1f);
        ApplyVolume();
        if (volumeSlider != null)
        {
            volumeSlider.value = masterVolume;
        }
    }

    // 给UI滑动条调用的设置音量方法
    public void SetVolume(float value)
    {
        masterVolume = value;
        ApplyVolume();
        UpdateVolumeIcon();
        PlayerPrefs.SetFloat("loudness", value); 
    }

    void ApplyVolume()
    {
        AudioListener.volume = masterVolume;
    }
    void UpdateVolumeIcon()
    {
        if (iconImage == null) return;

        if (masterVolume <= 0.01f)
        {
            iconImage.sprite = volumeOffSprite;
        }
        else
        {
            iconImage.sprite = volumeOnSprite;
        }
    }
    void Start()
    {
        if (volumeSlider != null)
        {
            volumeSlider.onValueChanged.RemoveAllListeners();//绑定清空
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }
}
