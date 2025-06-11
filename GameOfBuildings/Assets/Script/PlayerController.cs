using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;
//using UnityEngine.InputSystem.iOS;
using UnityEngine.UIElements;
using UnityEngine.UI;
using DG.Tweening;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Vector3 defaultScele;

    [SerializeField] private Transform PlayerTransform;

    [SerializeField] private Transform CameraTransform;

    [SerializeField] private LayerMask layerMask;

    //[SerializeField] float speed = 10.0f;

    [SerializeField] UnityEngine.UI.Image staminaGauge;
    [SerializeField] public float decreaseSpeed = 0.2f;

    [SerializeField] float maxStamina = 10.0f;
    [SerializeField] float stamina = 10.0f;
    [SerializeField] SheepController sheepController;
    //private float stamina;
    private float currentSpeed;
    private bool canDash = false;



    public static PlayerController instance;
    public Vector3 playerScale/*= defaultTransform.localScale*/;

    [SerializeField] public float defaultMoveSpeed = 10.0f;
    [SerializeField] public float maxMoveSpeed = 30.0f;
    public float maxDistance = 100.0f;
    public bool playerSquat;
    public bool playerDeath = false;
    //bool isSquat=false;

    private bool isGrounded;

    public void Awake()//�I�u�W�F�N�g�̏�����
    {
        instance = this;
    }

    private void Start()
    {
        playerSquat = false;
        //moveSpeed = defaultMoveSpeed;
        stamina = maxStamina;
        
    }

    void Update()
    {
        
        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;
        cameraForward.y = 0; // �㉺�̌X������
        cameraRight.y = 0;   // �㉺�̌X������

        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));//スティック入力をVector３に代入

        Quaternion horizontalRotation = Quaternion.AngleAxis(CameraTransform.eulerAngles.y, Vector3.up);

        Vector3 direction = horizontalRotation * input;
        //Debug.Log(direction);

        if (direction.sqrMagnitude > 0.01f)
        {
            PlayerTransform.rotation = Quaternion.LookRotation(direction);
        }

        if (direction.sqrMagnitude < 1.0f)
        {
            direction = direction.normalized;
        }

        if (Input.GetKey(KeyCode.LeftControl))//しゃがんでいるときの処理
        {
            playerSquat = true;//しゃがんでいる

            //playerScale=new Vector3(playerScale.x, 1.0f, playerScale.z);
            //PlayerTransform.localScale -= Vector3.Up * 0.5f;
            Debug.Log(playerSquat);
            if (playerSquat)
            {
                Vector3 playerPosition = new Vector3(PlayerTransform.position.x, 0.34f, PlayerTransform.position.z);
                playerScale = PlayerTransform.localScale;
                playerScale.y = Mathf.Max(1.0f, playerScale.y - 1.0f); //しゃがむ（Y座標を下げる）
                PlayerTransform.position = playerPosition;
                PlayerTransform.localScale = playerScale;
                direction *= defaultMoveSpeed;//しゃがんでいる時はダッシュできない
                //Debug.Log(playerScale);
            }

        }
        else
        {
            playerSquat = false;
            //Debug.Log(playerSquat);
            if (!playerSquat)
            {

                playerScale = defaultScele;
                playerScale.y = Mathf.Max(2.0f, playerScale.y + 1.0f);

                PlayerTransform.localScale = playerScale;
            }
            if (Input.GetKey(KeyCode.LeftShift) && stamina > 0.0f && canDash)
            {
                stamina = Mathf.Max(0f, stamina - Time.deltaTime);//スタミナが徐々に減る
                direction *= maxMoveSpeed;//加速する
                //canDash = true;
                //Debug.Log("ダッシュ");

            }
            else if (!Input.GetKey(KeyCode.LeftShift) || !canDash)
            {
                stamina = Mathf.Min(stamina + Time.deltaTime * 0.5f);//スタミナが徐々に増える
                direction *= defaultMoveSpeed;//速度を戻す
                //canDash = false;
                if (stamina >= maxStamina)//スタミナが上限を超えないようにする
                {
                    stamina = maxStamina;
                }
            }
            

            if (stamina < 0.0f)
            {
                canDash = false;
            }
            else /*if (stamina > 0.2f)*/
            {
                canDash = true;
            }
            //Debug.Log(canDash);
        }

        if (staminaGauge.fillAmount > 0.0f)
        {
            staminaGauge.fillAmount -= decreaseSpeed * Time.deltaTime;
        }

        //direction *= defaultMoveSpeed;

        direction.y = rb.angularVelocity.y;

        rb.linearVelocity = direction;//速度の計算結果を最後に代入する

        staminaGauge.fillAmount = stamina/maxStamina ;
        
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            playerDeath = true;
            // ゲームオーバーシーンの名前を入力したら完了
            SceneManager.LoadScene("GameOverScene");
        }
    }


    //private void OnCollisionEnter(Collision collision2)
    //{

    //}

}
