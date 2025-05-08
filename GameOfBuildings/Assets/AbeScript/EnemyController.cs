using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject[] radomTargetPoint;
    [SerializeField] private bool isLookPlayer = false;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isLookPlayer)
        {
            agent.SetDestination(player.position);

        }
        else
        {
            
        }
    }
}
