using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    private NavMeshAgent navAgent = null;
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private Transform enemyTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
        enemyController = GetComponent<EnemyController>();
        navAgent.SetDestination(enemyController.GetDestination());
    }

    // Update is called once per frame
    void Update()
    {
        if(Vector3.Distance(transform.position, enemyController.GetDestination()) < 1.5f)
        {
            enemyController.CreateDestination();
            navAgent.SetDestination(enemyController.GetDestination());
        }
    }
}
