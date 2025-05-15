using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform MyCamera;
    [SerializeField] float mouseSensitivity = 1.0f;
    //[SerializeField] private PlayerController playerController;
    //public PlayerController playerController;
    private float yaw, pitch;
    public float speed = 1.0f;
    public bool isSquat=false;

    void Start()
    {
        Cursor.visible = false;
        //playerController = GetComponent<PlayerController>();
        
        //Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        //Debug.Log("hit");
        //if (PlayerController.instance.playerSquat)
        //{
        //        Vector3 cameraPos = MyCamera.position;
        //        cameraPos.y -= 1.5f;
        //        MyCamera.position = cameraPos;
        //    Debug.Log(cameraPos);
        //}
        //Debug.Log(isSquat);
    }

    //カメラの移動や回転はUpdateが終わった後に実行されるLateUpdateで行うと安定する
    void LateUpdate()
    {
        isSquat = false;

        MyCamera.position = target.position;
        //Debug.Log(target.position);

        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;

        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -60.0f, 60.0f);

        MyCamera.eulerAngles = new Vector3(pitch, yaw, 0.0f);

        
    }

    

    //public bool IsSquat(bool isSquat)
    //{
    //    return isSquat;
    //}
}
