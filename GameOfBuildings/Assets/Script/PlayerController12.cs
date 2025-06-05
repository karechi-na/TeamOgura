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

    [SerializeField] private Transform bill = null;

    //Y軸回転
    public float yRotation = 0.0f;
    //カメラのX軸回転（ピッチ）
    private float xRotation = 0.0f;

    private bool isOnly = false;

    private void Start()
    {
        //rayを飛ばす
        RaycastHit hit;

        //rayをプレイヤーの下方向に当たるまで無限に飛ばす
        if (Physics.Raycast(transform.position, Vector3.down, out hit, Mathf.Infinity))
        {
            //プレイヤーのサイズの半分の大きさ取得
            float halfHeight = GetComponent<Collider>().bounds.extents.y;

            //プレイヤーを地面に着地させる
            transform.position = new Vector3(transform.position.x,
                                             hit.point.y + halfHeight + 0.1f,
                                             transform.position.z);
        }
        isOnly = true;

        cameraTransform.rotation = transform.rotation;
    }

    void Update()
    {
        if (gameManager.isPlayerMove)
        {
            //if (isOnly)
            //{
            //    cameraTransform.Rotate(0.0f, -90.0f, 0.0f);
            //    Debug.Log("LookAt");
            //    isOnly = false;
            //}

            //isOnlyを使い一度だけ実行されるようにする
            //if (isOnly)
            //{
            //    Debug.Log("カメラの位置をプレイヤーの位置に合わせる");
            //    //カメラの位置をプレイヤーの位置に合わせる
            //    cameraTransform.position = transform.position + new Vector3(0.0f, 1.5f, 0.0f);
            //    //カメラの向きをプレイヤーの向きに合わせる
            //    cameraTransform.rotation = transform.rotation;
            //    isOnly = false;
            //}

            //マウスのX方向の移動量を取得
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            // マウスのY方向の移動量を取得
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            //Y回転にマウスを移動量を与える
            yRotation += mouseX;

            // X回転にマウスを移動量を与える（上下、逆方向にするのが一般的）
            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f); // 上下の回転を制限

            //与えたY回転の文回転させる
            transform.rotation = Quaternion.Euler(0.0f, yRotation, 0.0f);

            // カメラの上下回転
            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0.0f, 0.0f);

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

            //左シフトキーが押されたら移動速度を上げる
            if (Input.GetKeyDown(KeyCode.LeftShift))
            {
                moveSpeed += 2.0f;
            }
            //左シフトキーが離されたら移動速度を元に戻す
            if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                moveSpeed -= 2.0f;
                //移動速度が0以下にならないようにする
                if (moveSpeed < 0.0f)
                {
                    moveSpeed = 0.0f;
                }
            }

            //移動
            rb.linearVelocity = moveDir * moveSpeed + new Vector3(0.0f, rb.linearVelocity.y, 0.0f);
        }

    }
}
