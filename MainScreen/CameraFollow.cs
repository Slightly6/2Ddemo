using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("跟随目标")]
    public Transform player;

    [Header("跟随顺滑度")]
    [Tooltip("数值越小跟随越丝滑，越大越生硬，推荐5-10")]
    public float smoothSpeed = 8f;

    [Header("相机偏移")]
    public Vector3 offset = new Vector3(0, 0, -10);

    [Header("地图边界限制")]
    public bool limitBounds = true;
    public float minX, maxX;
    public float minY, maxY;

    void LateUpdate()
    {
        Vector3 targetPos = player.position + offset;
        Vector3 smoothPos = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);

        if (limitBounds)
        {
            smoothPos.x = Mathf.Clamp(smoothPos.x, minX, maxX);
            smoothPos.y = Mathf.Clamp(smoothPos.y, minY, maxY);
        }

        // 最终赋值位置
        transform.position = smoothPos;
    }
}