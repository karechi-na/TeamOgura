using System.Collections;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    // 25秒経つと敵は消滅
    // 10秒経つと再度出現

    [SerializeField] private EnemyController enemyController = null;
    [SerializeField] private Rigidbody prefab = null;
    [SerializeField] private GameObject player = null;
    [SerializeField] private GameObject[] targets = null;
    [SerializeField] private Transform[] spawnPoint = null;
    [SerializeField] private int targetsNumber = 0;
    [SerializeField] private int targetsSpawnPoint = 0;
    [SerializeField] private bool isSpawnEnemy = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {



    }

    // Update is called once per frame
    void Update()
    {

    }

    private IEnumerator EnemySpawnAndDestroy()
    {
        if (targetsNumber < targets.Length - 1)
        {
            targetsNumber++;
        }
        else
        {
            targetsNumber = 0;
        }

        Vector3 targetsPosition = targets[targetsNumber].transform.position;

        Vector3 playerPosition = player.transform.position;

        float distance = Vector3.Distance(targetsPosition, playerPosition);

        // Distanceが最小の所以外に生成する処理を書く

        if (distance <= 100.0f)
        {

            targets = new GameObject[targetsNumber];
            
            


            // 生成の処理


        }


    }
}
