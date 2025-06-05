using UnityEngine;

public class CameraTransition : MonoBehaviour
{
    [Header("プレイヤー")]
    [SerializeField] private GameObject player = null;

    [Header("プレイヤーの座標取得")]
    [SerializeField] private Transform playerPosition = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.rotation = Quaternion.Euler(0.0f, -90.0f, 0.0f);
        //プレイヤーの子オブジェクトにする
        transform.SetParent(playerPosition);

        //プレイヤーの位置に変更
        transform.localPosition = new Vector3(0.0f, 0.0f, 0.0f);

        //常にプレイヤーの方を見るようにする
        //transform.LookAt(playerPosition);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
