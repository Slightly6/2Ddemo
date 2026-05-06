using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PortalTrigger : MonoBehaviour
{
    [Header("关卡名字")]
    public string levelName = "Level1";

    [Header("提示文字")]
    public TextMeshProUGUI tipText;

    private bool isInRange = false;
    void Start()
    {
        if (tipText != null)
        {
            tipText.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInRange = true; // 标记在范围内
            if (tipText != null)
            {
                tipText.gameObject.SetActive(true);
            }
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isInRange = false; // 标记不在范围内
            if (tipText != null)
            {
                tipText.gameObject.SetActive(false);
            }
        }
    }
    void Update()
    {
        if (isInRange && Input.GetKeyDown(KeyCode.E))
        {
            EnterLevel(); // 进入关卡
        }
    }
    void EnterLevel()
    {
        SceneManager.LoadScene(levelName);
    }

}