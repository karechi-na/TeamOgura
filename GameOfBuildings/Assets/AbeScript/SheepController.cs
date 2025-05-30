using UnityEngine;
using UnityEngine.AI;

public class SheepController : MonoBehaviour
{
    [SerializeField] private Transform player = null;
    [SerializeField] public bool isChase = false;
    [SerializeField] public bool isAccompany = false;//プレイヤーに付いていく範囲にイルカの判定
    [SerializeField] public bool isFirstBattle = false;
    [SerializeField] public int firstBattleCount = 0;
    private NavMeshAgent navAgent = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isChase)
        {
            // プレイヤーを追いかける
            navAgent = GetComponent<NavMeshAgent>();
            navAgent.SetDestination(player.position);
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player Entered Sheep Trigger");
            //Debug.Log(isChase);
            isChase = true;

            firstBattleCount++;

            if (firstBattleCount == 1)
            {

                Debug.Log("First Battle Start!");
                isFirstBattle = true;
                Debug.Log(isFirstBattle);
            }
            
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isChase = false;
        }
    }

    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isAccompany = true;
            Debug.Log(isAccompany);
        }
    }
}
