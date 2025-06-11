using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;

    [SerializeField] private EnemyGenerator enemyGenerator = null;

    // プレイヤーの位置
    [SerializeField] private Transform player;

    [SerializeField] private Transform enemyTransform = null;

    // 目的地
    [SerializeField] private Vector3 destination;

    // 目的地の位置を配列で保存
    [SerializeField] public Transform[] targets;

    // 配列番号を指定するための変数
    [SerializeField] private int order = 0;

    // 敵の目的地を順番通りかランダムにするかを選択
    public enum Route { inOrder, random }

    public Route route;

    // プレイヤーを発見したかしてないかの判定
    [SerializeField] private bool isLookPlayer = false;

    [SerializeField] private float deathTime = 0.0f;




    void Start()
    {
        Debug.Log("5");
        SetDestination(transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        deathTime -= Time.deltaTime;

        if (deathTime <= 0)
        {
            Destroy(gameObject);
        }

        // プレイヤーを見つけた時、プレイヤーを追いかける
        agent.SetDestination(player.position);

    }

    /// <summary>
    /// 順番通りかランダムかどちらか選ぶ
    /// </summary>
    public void CreateDestination()
    {
        if (route == Route.inOrder)
        {
            // 順番通り
            CreateInOrderDestination();
        }
        else if (route == Route.random)
        {

            Debug.Log("1");
            // ランダム
            CreateRandomDestination();
        }
    }

    /// <summary>
    /// 配列の順番通りに選ばれる
    /// </summary>
    private void CreateInOrderDestination()
    {
        if (isLookPlayer)
        {
            Debug.Log("あ");

            // プレイヤーを見つけた時、プレイヤーを追いかける
            agent.SetDestination(player.position);

        }
        else
        {
            // プレイヤーを見つけていないとき、目的地に向かって俳諧する処理(順番通り)

            if (order < targets.Length - 1)
            {
                order++;
                SetDestination(new Vector3(targets[order].transform.position.x, 0, targets[order].position.z));
            }
            else
            {
                order = 0;
                SetDestination(new Vector3(targets[order].transform.position.x, 0, targets[order].position.z));
            }
        }
    }

    /// <summary>
    /// 配列をランダムに選択する
    /// </summary>
    private void CreateRandomDestination()
    {
        Debug.Log("2");

        // ランダムの処理
        int num = Random.Range(0, targets.Length);
        SetDestination(new Vector3(targets[num].transform.position.x, 0, targets[num].transform.position.z));
        Debug.Log(num);
    }

    public Vector3 GetDestination()
    {
        return destination;
    }

    public void SetDestination(Vector3 position)
    {
        destination = position;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isLookPlayer = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isLookPlayer = false;
        }
    }


}
