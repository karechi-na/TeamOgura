using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("文字表示スクリプト")]
    [SerializeField] private GameObject characterFeed = null;

    [Header("文字表示TextMeshPro")]
    [SerializeField] private TextMeshProUGUI conversations = null;

    [Header("羊が鳴いたらマンホールの方向に向く矢印")]
    [SerializeField] private GameObject manHoleArrow = null;

    [Header("プレイヤー")]
    [SerializeField] private Transform player = null;

    [Header("ビル君の座標")]
    [SerializeField] private Transform bill = null;

    [Header("マンホールの座標")]
    [SerializeField] private Transform manhole = null;

    [Header("マンホールに向ける矢印管理スクリプト")]
    [SerializeField] private SheepArrowManager sheepArrowManager = null;

    [Header("ビルのシーンで流れる音")]
    [SerializeField] private AudioClip environmentalSound = null;

    [Header("下水道のゲームマネージャー")]
    [SerializeField] private SewerGameManager sewerGameManager = null;

    //オーディオソース
    private AudioSource audioSource = null;

    //スクリプタブルオブジェクトの配列の表示させる最終番地を指定
    public int talkSetActive = 0;

    public int nextTalkStart = 0;

    [Header("会話の中断を防ぐbool")]
    public bool isTalkProgress = false;

    [Header("プレイヤーが動けるか")]
    public bool isPlayerMove = false;

    private bool isSheepCry = false;

    //会話が終わったかの判定
    private bool isTalkEnd = false;

    //仮の矢印表示条件
    private float time = 0.0f;

    //マンホールとの距離
    private float direction = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //最初のビルとの会話で表示させる文の数
        talkSetActive = 4;

        //マンホールに向き続ける矢印を非表示に
        manHoleArrow.SetActive(false);

        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //if ()
        //{
        //会話を進める
        characterFeed.SetActive(true);
        //会話が終わったら
        if (isTalkProgress)
        {
            //左クリックしたら会話UIを消す
            if (Input.GetMouseButtonDown(0))
            {
                characterFeed.SetActive(false);
                conversations.text = "";

                nextTalkStart = talkSetActive;
                isTalkEnd = true;
            }
        }

        //会話UIが消えたら
        if (isTalkEnd)
        {
            //プレイヤーが動かせるようになる
            isPlayerMove = true;

            time += Time.deltaTime;
            //条件を満たしたら羊が鳴いて矢印が表示
            if (time >= 5.0f)
            {
                manHoleArrow.SetActive(true);
            }
        }
        direction = (manhole.position - player.position).magnitude;

        if ((direction = (manhole.position - player.position).sqrMagnitude) <= 3.0f)
        {
            SceneManager.LoadScene("SewerScene");
        }
        //}

        //if ()
        //{
        //マンホールの位置から再開
        player.transform.position = manhole.position + new Vector3(0.0f, 1.0f, 0.0f);
        //ビル君へのベクトルの長さを測る
        Vector3 billDirection = bill.position - player.position;
        //ビル君との距離が一定値以下なら実行
        if (billDirection.x <= 3.0f || billDirection.z <= 3.0f)
        {
            //プレイヤーの動きを止める
            isPlayerMove = false;
            //ビル君との会話の最終番地を指定
            talkSetActive = 8;
            //ビル君の方向を向く
            transform.LookAt(bill.position);
            //ビル君との会話を開始
            characterFeed.SetActive(true);
        }
        //}
    }
}
