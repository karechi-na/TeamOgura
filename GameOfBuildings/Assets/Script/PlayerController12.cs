using UnityEngine;

public class PlayerController12 : MonoBehaviour
{
    [Header("ゲームマネージャー")]
    [SerializeField] private GameManager gameManager = null;

    [Header("プレイヤーのリジッドボディ")]
    [SerializeField] private Rigidbody rb = null;

    [Header("移動速度")]
    [SerializeField] private float moveSpeed = 1.0f;

    [Header("マウス感度")]
    [SerializeField] private float mouseSensitivity = 150.0f;

    [Header("カメラ座標")]
    [SerializeField] private Transform cameraTransform = null;

    [Header("Y軸回転")]
    private float yRotation = 0.0f;

    public float halfHeight = 0.0f;

    private void Start()
    {
        //rayを飛ばす
        RaycastHit hit;

        //rayをプレイヤーの下方向に当たるまで無限に飛ばす
        if (Physics.Raycast(transform.position, Vector3.down, out hit, Mathf.Infinity))
        {
            //プレイヤーのサイズの半分の大きさ取得
            halfHeight = GetComponent<Collider>().bounds.extents.y;

            //プレイヤーを地面に着地させる
            transform.position = new Vector3(transform.position.x,
                                             hit.point.y + halfHeight + 0.1f,
                                             transform.position.z);
        }
    }

    void Update()
    {
        if (gameManager.isPlayerMove)
        {
            //マウスのX方向の移動量を取得
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;

            //Y回転にマウスを移動量を与える
            yRotation += mouseX;

            //与えたY回転の文回転させる
            transform.rotation = Quaternion.Euler(0.0f, yRotation, 0.0f);

            //WASDキー等移動量を取得しVector3型変数に格納
            Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));

            //カメラの前後方向
            Vector3 camForward = cameraTransform.forward;
            //カメラの左右方向
            Vector3 camRight = cameraTransform.right;
            //y方向には動かないように0を与える
            camForward.y = 0.0f;
            camRight.y = 0.0f;
            //ベクトルを1にして移動速度を安定させる
            camForward.Normalize();
            camRight.Normalize();

            //前後左右方向同時に移動できるようにVector3型変数ひとつで一元管理
            Vector3 moveDir = (camForward * input.z + camRight * input.x).normalized;

            //移動
            rb.linearVelocity = moveDir * moveSpeed + new Vector3(0.0f, rb.linearVelocity.y, 0.0f);
        }

    }
}
