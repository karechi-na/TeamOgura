using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyGenerator : MonoBehaviour
{


    [SerializeField] private EnemyController enemyController = null;
    [SerializeField] private SheepController sheepController = null;
    [SerializeField] private Rigidbody prefab = null;
    [SerializeField] private GameObject player = null;
    [SerializeField] private GameObject enemy = null;
    [SerializeField] private GameObject[] targets = null;
    [SerializeField] private Transform[] spawnPoint = null;
    [SerializeField] private int targetsNumber = 0;
    [SerializeField] private int targetsSpawnPoint = 0;
    [SerializeField] private bool isSpawnEnemy = false;
    [SerializeField] private bool isOneTime = false;
    [SerializeField] public bool isDestroyEnemy = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        StartCoroutine(EnemySpawnAndDestroy());
    }

    // Update is called once per frame
    void Update()
    {

    }

    private IEnumerator EnemySpawnAndDestroy()
    {
        if (sheepController)
        {
            if (isOneTime)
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

                if (100.0f <= distance)
                {
                    yield return new WaitForSeconds(10.0f);

                    // 生成の処理
                    spawnPoint = new Transform[targetsNumber];

                    Instantiate(prefab, spawnPoint[Random.Range(0, spawnPoint.Length)]);

                    // 25秒経つと敵は消滅
                    // 10秒経つと再度出現の処理を書く

                    yield return new WaitForSeconds(25.0f);

                    isDestroyEnemy = true;
                    
                }
            }
            else
            {
                isOneTime = true;

                // 最初だけ湧く位置固定。配列番号を指定してのinstansiateをする。
            }
        }


        isDestroyEnemy = false;

        StartCoroutine(EnemySpawnAndDestroy());

        yield break;
    }
}
