using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    private NavMeshAgent navAgent = null;
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private Transform enemyTransform;
    [SerializeField] private EnemyGenerator enemyGenerator = null;

    private void Start()
    {
        navAgent = GetComponent<NavMeshAgent>();
        enemyController = GetComponent<EnemyController>();
        navAgent.SetDestination(enemyController.GetDestination());
    }

    private void Update()
    {
        var a = new Vector3(transform.position.x, 0.0f, transform.position.z);
        var b = new Vector3(enemyController.GetDestination().x, 0.0f, enemyController.GetDestination().z);

        if (Vector3.Distance(a, b) < 1.5f)
        {
            enemyController.CreateDestination();
            navAgent.SetDestination(enemyController.GetDestination());
        }
    }
}
