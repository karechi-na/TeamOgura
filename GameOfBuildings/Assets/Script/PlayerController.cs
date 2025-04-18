using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;

    [SerializeField] private Transform PlayerTran;

    [SerializeField] private Transform CameraTran;

    [SerializeField] private LayerMask layerMask;

    public float moveSpeed = 10f;
    public float maxDistance = 100f;

    private bool isGrounded;

    void Update()
    {
        //Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0.0f,
        //    Input.GetAxis("Vertical"));

        //Quaternion horizontalRotation =Quaternion.AngleAxis(CameraTran.eulerAngles. y,
        //    Vector3.up);

        //Vector3 direction = horizontalRotation * input;

        // 移動処理
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;
        cameraForward.y = 0; // 上下の傾き無視
        cameraRight.y = 0;   // 上下の傾き無視

        //カメラの向いている方向に力を加える
        Vector3 movement = (cameraForward * moveVertical + cameraRight * moveHorizontal) * moveSpeed;
        rb.AddForce(movement, ForceMode.Force);

        // プレイヤーの向きをカメラ方向に合わせる
        if (movement != Vector3.zero)
        {
            transform.forward = movement;
        }
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    if (collision.gameObject.CompareTag("Ground"))
    //    {
    //        isGrounded = true;
    //    }
    //}

    //private void OnCollisionExit(Collision collision)
    //{
    //    if (collision.gameObject.CompareTag("Ground"))
    //    {
    //        isGrounded = false;
    //    }
    //}
}
