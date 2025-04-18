using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform MyCamera;
    [SerializeField] float mouseSensitivity = 1.0f;
    private float yaw, pitch;

    void Start()
    {
        Cursor.visible = false;

        //Cursor.lockState = CursorLockMode.Locked;
    }

    //カメラの移動や回転はUpdateが終わった後に実行されるLateUpdateで行うと安定する
    void LateUpdate()
    {
        MyCamera.position = target.position;

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;

        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -60.0f, 60.0f);

        MyCamera.eulerAngles = new Vector3(pitch, yaw, 0.0f);
    }
}
