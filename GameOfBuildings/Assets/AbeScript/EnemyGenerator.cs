using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyGenerator : MonoBehaviour
{


    [SerializeField] private EnemyController enemyController = null;
    [SerializeField] private SheepController sheepController = null;
    [SerializeField] private GameObject prefab = null;
    [SerializeField] private Transform player = null;
    [SerializeField] private GameObject enemy = null;
    [SerializeField] private GameObject[] targets = null;
    [SerializeField] private Transform[] spawnPoint = null;
    [SerializeField] private int targetsNumber = 0;
    [SerializeField] private int targetsSpawnPoint = 0;
    [SerializeField] private bool isSpawnEnemy = false;
    [SerializeField] private bool isOneTime = false;
    [SerializeField] public bool isDestroyEnemy = false;
    [SerializeField] private int destroyTime = 25;
    [SerializeField] private bool isWait1 = false;
    [SerializeField] private bool isWait2 = false;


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
        //isDestroyEnemy = false;

        //// 生成する
        //Instantiate(prefab, spawnPoint[Random.Range(0, spawnPoint.Length)].localPosition, Quaternion.identity);

        //yield return new WaitForSeconds(destroyTime);

        //isDestroyEnemy = true;

        //StartCoroutine(EnemySpawnAndDestroy());

        //yield break;

        //if (sheepController.isFirstBattle)
        if (targetsNumber < targets.Length - 1)
        {
            targetsNumber++;
        }
        else
        {
            targetsNumber = 0;
        }

        //{
        if (!isDestroyEnemy)
        {


            if (isOneTime)
            {
                Vector3 targetsPosition = targets[targetsNumber].transform.position;

                Vector3 playerPosition = player.transform.position;

                float distance = Vector3.Distance(playerPosition, targetsPosition);

                // Distanceが最小の所以外に生成する処理を書く
                Debug.Log(distance);

                if (distance >= 100.0f)
                {
                    yield return new WaitForSeconds(10.0f);
                    // 生成の処理
                    //spawnPoint = new Transform[targetsNumber];


                    Debug.Log("ｇはいおｆｄ");
                    Instantiate(prefab, spawnPoint[Random.Range(0, spawnPoint.Length)].localPosition, Quaternion.identity);

                    // 25秒経つと敵は消滅
                    // 10秒経つと再度出現の処理を書く

                    yield return new WaitForSeconds(25.0f);

                }
            }
            else
            {
                // 最初だけ湧く位置固定。配列番号を指定してのinstansiateをする。
                Instantiate(prefab, spawnPoint[5].localPosition, Quaternion.identity);

                yield return new WaitForSeconds(25.0f);

                isOneTime = true;

            }

            isDestroyEnemy = false;
        }


        StartCoroutine(EnemySpawnAndDestroy());



        yield break;
    }
}



