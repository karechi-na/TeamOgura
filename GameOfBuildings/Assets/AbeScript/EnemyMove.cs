using UnityEngine;
using UnityEngine.AI;

public class EnemyMove : MonoBehaviour
{
    private NavMeshAgent navAgent = null;
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private Transform enemyTransform;
    [SerializeField] private EnemyGenerator enemyGenerator = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("3");
        navAgent = GetComponent<NavMeshAgent>();
        enemyController = GetComponent<EnemyController>();
        navAgent.SetDestination(enemyController.GetDestination());
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log($"5{transform.position}, {enemyController.GetDestination()}");

        var a = new Vector3(transform.position.x, 0.0f, transform.position.z);
        var b = new Vector3(enemyController.GetDestination().x, 0.0f, enemyController.GetDestination().z);
        //Debug.Log($"4{Vector3.Distance(a, b)}");

        if (Vector3.Distance(a, b) < 1.5f)
        {
            Debug.Log("‚™m©“c");
            enemyController.CreateDestination();
            navAgent.SetDestination(enemyController.GetDestination());
        }
    }
}
