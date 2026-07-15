using Cinemachine;
using UnityEngine;

public class CameraContrller : MonoBehaviour
{
    public float sensitivity = 2f;
    public float minVerticalAngle = -80f;  // 最大向上角度（负值表示向上）
    public float maxVerticalAngle = 80f;   // 最大向下角度

    private float yaw = 0f;    // 水平旋转（绕世界 Y 轴）
    private float pitch = 0f;  // 垂直旋转（绕本地 X 轴）

    void Start()
    {
        // 初始化角度为当前旋转
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        CinemachineVirtualCamera obj= GameObject.Find("VirtualCamera").GetComponent<CinemachineVirtualCamera>();
        obj.Follow = transform;
        obj.LookAt = transform;

        // 锁定光标（可选）
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {

        // 获取鼠标移动增量
        Vector2 mouseDelta = InputManager.GetInstance().LookInput;

            // 更新水平角度（左右）
            yaw += mouseDelta.x * sensitivity;

            // 更新垂直角度（上下），注意鼠标上移是负值，所以减去
            pitch -= mouseDelta.y * sensitivity;

            // 限制垂直角度范围
            pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);

            // 应用旋转
            transform.rotation = Quaternion.Euler(pitch, yaw, 0f); 
        
    }
}