using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SheepArrowManager : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private GameObject player = null;

    [Header("プレイヤーの座標")]
    [SerializeField] private Transform playerVector = null;

    [Header("プレイヤーから離したい距離")]
    [SerializeField] private float distanceFromPlayer = 0.0f;

    
    //羊が泣いたらtrue
    private bool isSheepCry = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSheepCry =  true;
    }

    // Update is called once per frame
    void Update()
    {
        //羊が鳴いたら実行
        if (isSheepCry)
        {
            //マンホールタグをオブジェクトを探す
            GameObject manhole = GameObject.FindGameObjectWithTag("Manhole");

            // 1. プレイヤーからターゲットへの方向ベクトル
            Vector3 direction = manhole.transform.position - playerVector.position;

            // Y軸無視したい場合（XZ平面でのみ）
            direction.y = 0; 

            // 2. 単位ベクトルにして距離をかける
            Vector3 offset = direction.normalized * distanceFromPlayer;

            // 3. 矢印をプレイヤーの前方に配置
            this.transform.position = playerVector.position + offset;

            // 4. ターゲットの方向を見る
            transform.LookAt(manhole.transform);
        }
    }
}
