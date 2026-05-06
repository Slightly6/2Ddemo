using UnityEngine;

public class AudioController : MonoBehaviour
{
    public AudioClip testSound;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (testSound == null)
            {
                Debug.LogError("❌ 音效为空！");
                return;
            }

            // 只用Unity最稳定的静态播放方式，不需要任何组件
            Debug.Log("▶️ 播放：" + testSound.name);
            AudioSource.PlayClipAtPoint(testSound, Vector3.zero);
        }
    }
}