using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Menus : MonoBehaviour
{
    public GameObject settingsPanel; // 把你的音量面板拖进来
    public Slider volumeSlider;     // 把滑动条拖进来

    void Update()
    {
        // 按下ESC键时，和点击Setting按钮做一样的事
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleSettings();
        }
    }
    public void ChangeScene(int index)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(index); // 加载游戏场景
    }
    public void ToggleSettings()
    {
        bool isOpen = !settingsPanel.activeSelf;
        settingsPanel.SetActive(isOpen);

        Time.timeScale = isOpen ? 0 : 1;
    }
    public void Loudness(float value)
    {
        if (VolumeManager.instance != null)
        {
            VolumeManager.instance.SetVolume(value);
        }
    }


    public void QuitGame()
    {
        Application.Quit(); // 退出游戏
    }

}
