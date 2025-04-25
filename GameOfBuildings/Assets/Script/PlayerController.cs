using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.InputSystem.iOS;
using UnityEngine.UIElements;
using DG.Tweening;
//しゃがむ情報をプレイヤーに移す
//わからなかったらメンバーに聞く

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Vector3 defaultScele;

    [SerializeField] private Transform PlayerTransform;
    [SerializeField] private Transform defaultTransform;

    [SerializeField] private Transform CameraTransform;

    [SerializeField] private LayerMask layerMask;
    [SerializeField] private float returnDelay = 0.0f;   // 元に戻すまでの秒数


    public static PlayerController instance;
    public Vector3 playerScale/*= defaultTransform.localScale*/;

    public float moveSpeed = 10.0f;
    public float maxDistance = 100.0f;
    public bool playerSquat;
    //bool isSquat=false;
    
    private bool isGrounded;

    public void Awake()//オブジェクトの初期化
    {
        instance = this;
    }

    private void Start()
    {
        playerSquat = false;
        //defaultScele = defaultTransform.localScale;
        //Vector3 playerDefaultScele = defaultTransform.localScale;
        //cameraController = FindObjectOfType<CameraController>();
    }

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

        moveSpeed = 8f;

        if (Input.GetKey(KeyCode.LeftControl))
        {
            playerSquat = true;//しゃがんでいる
            
            //playerScale=new Vector3(playerScale.x, 1.0f, playerScale.z);
            //PlayerTransform.localScale -= Vector3.Up * 0.5f;
            Debug.Log(playerSquat);
            if(playerSquat )
            {
                playerScale = PlayerTransform.localScale;
                playerScale.y = Mathf.Max(1.0f, playerScale.y - 1.0f); // y=0.1未満にならないように制限
                PlayerTransform.localScale = playerScale;
                moveSpeed = 8f;
                Debug.Log(playerScale);
            }
            
        }
        else
        {
            playerSquat = false;
            Debug.Log(playerSquat);
            if (!playerSquat)
            {

                playerScale = defaultScele;
                playerScale.y = Mathf.Max(2.0f, playerScale.y + 1.0f);
                PlayerTransform.localScale = playerScale;
                //PlayerTransform.DOScale(defaultScele, returnDelay);
                //PlayerTransform.DOScale(new Vector3(1,))
                //playerScale =defaultTransform.localScale;
            }
            if (Input.GetKey(KeyCode.LeftShift))
            {
                moveSpeed = 15.0f;
            }

        }

        //if (cameraController != null)
        //{
        //    if (cameraController.isSquat)
        //    {
        //        playerSquat = true;
        //        moveSpeed = 8f;
        //        Debug.Log(moveSpeed);
        //    }


        //}
        //else if (cameraController != null)
        //{
        //    if(!playerSquat)
        //    {
        //        
        //    }
        //}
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
