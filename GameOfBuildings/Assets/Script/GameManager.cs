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

    [Header("マンホールの座標")]
    [SerializeField] private Transform manhole = null;

    [Header("マンホールに向ける矢印管理スクリプト")]
    [SerializeField] private SheepArrowManager sheepArrowManager = null;

    //スクリプタブルオブジェクトの配列の表示させる最終番地を指定
    public int talkSetActive = 0;

    private int nextTalkStart = 0;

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
    }

    // Update is called once per frame
    void Update()
    {
        //会話を進める
        characterFeed.SetActive(true);
        //会話が終わったら
        if (isTalkProgress)
        {
            //左クリックしたら会話UIを消す
            if (Input.GetMouseButtonDown(0))
            {
                Debug.Log("いいえぇぇぇ");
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
        Debug.Log(direction);
        if ((direction = (manhole.position - player.position).sqrMagnitude) == 2.0f)
        {
            Debug.Log("ついたよ");
            //SceneManager.LoadScene("");
        }


    }
}
