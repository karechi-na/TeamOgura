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

    private void Update()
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
            isChase = true;

            firstBattleCount++;

            if (firstBattleCount == 1)
            {
                isFirstBattle = true;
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
        }
    }
}
