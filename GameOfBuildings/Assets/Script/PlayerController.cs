using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.iOS;
using UnityEngine.UIElements;
using DG.Tweening;
//���Ⴊ�ޏ����v���C���[�Ɉڂ�
//�킩��Ȃ������烁���o�[�ɕ���

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Vector3 defaultScele;

    [SerializeField] private Transform PlayerTransform;
    [SerializeField] private Transform defaultTransform;

    [SerializeField] private Transform CameraTransform;

    [SerializeField] private LayerMask layerMask;

    //[SerializeField] float speed = 10.0f;
    [SerializeField] float maxStamina = 10.0f;
    [SerializeField] float stamina = 10.0f;
    //private float stamina;
    //private float currentSpeed;
    private bool canDash = false;



    public static PlayerController instance;
    public Vector3 playerScale/*= defaultTransform.localScale*/;

    [SerializeField] public float defaultMoveSpeed = 10.0f;
    [SerializeField] public float maxMoveSpeed = 30.0f;
    [SerializeField] public float speed;
    public float maxDistance = 100.0f;
    public bool playerSquat;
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

        // �ړ�����
        //float moveHorizontal = Input.GetAxis("Horizontal");
        //float moveVertical = Input.GetAxis("Vertical");

        Vector3 cameraForward = Camera.main.transform.forward;
        Vector3 cameraRight = Camera.main.transform.right;
        cameraForward.y = 0; // �㉺�̌X������
        cameraRight.y = 0;   // �㉺�̌X������

        Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0.0f, Input.GetAxis("Vertical"));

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

        
    

        ////�J�����̌����Ă�������ɗ͂�������
        //Vector3 movement = (cameraForward * moveVertical + cameraRight * moveHorizontal) * moveSpeed;
        ////Debug.Log(moveSpeed);
        //rb.AddForce(movement, ForceMode.Force);

        // �v���C���[�̌������J���������ɍ��킹��
        //if (movement != Vector3.zero)
        //{
        //    transform.forward = movement;
        //}

        //moveSpeed = 8f;

        if (Input.GetKey(KeyCode.LeftControl))
        {
            playerSquat = true;//���Ⴊ��ł���

            //playerScale=new Vector3(playerScale.x, 1.0f, playerScale.z);
            //PlayerTransform.localScale -= Vector3.Up * 0.5f;
            Debug.Log(playerSquat);
            if (playerSquat)
            {
                playerScale = PlayerTransform.localScale;
                playerScale.y = Mathf.Max(1.0f, playerScale.y - 1.0f); // y=0.1�����ɂȂ�Ȃ��悤�ɐ���
                PlayerTransform.localScale = playerScale;
                direction *= defaultMoveSpeed;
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
                //PlayerTransform.DOScale(defaultScele, returnDelay);
                //PlayerTransform.DOScale(new Vector3(1,))
                //playerScale =defaultTransform.localScale;
            }
            if (Input.GetKey(KeyCode.LeftShift) && stamina > 0 && canDash)
            {
                stamina = Mathf.Max(0f, stamina - Time.deltaTime);
                direction *= maxMoveSpeed;//�������̃X�s�[�h
                //canDash = true;
                Debug.Log("ダッシュ");

            }
            else if (!Input.GetKey(KeyCode.LeftShift) || !canDash)
            {
                stamina = Mathf.Min(stamina + Time.deltaTime);//�X�^�~�i�����X�ɑ�����
                direction *= defaultMoveSpeed;//�f�t�H���g�̃X�s�[�h
                //canDash = false;
                if (stamina >= maxStamina)//���݂̃X�^�~�i�������ɑ����Ȃ��悤�ɂ���
                {
                    stamina = maxStamina;
                }
            }

            if (stamina <= 0.0f)
            {
                canDash = false;
            }
            else if (stamina > 0.0f)
            {
                canDash = true;
            }
            Debug.Log(canDash);
        }

        //direction *= defaultMoveSpeed;

        direction.y = rb.angularVelocity.y;

        rb.linearVelocity = direction;//速度の計算結果を最後に代入する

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


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // ゲームオーバーシーンの名前を入力したら完了
            //SceneManager.LoadScene("");
        }
    }

    //private void OnCollisionExit(Collision collision)
    //{
    //    if (collision.gameObject.CompareTag("Ground"))
    //    {
    //        isGrounded = false;
    //    }
    //}
}
