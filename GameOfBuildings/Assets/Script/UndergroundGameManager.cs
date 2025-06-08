using UnityEngine;
using TMPro;

public class UnderGroundGameManager:MonoBehaviour
{
    //コンポーネントに登録
    [Header("羊を見つける")]
    [SerializeField]private bool findSheep=false;//羊を見つけたら
    [Header("敵が出現")]
    [SerializeField]private bool appearanceEnemy = false;//敵が出現
    [Header("敵に当たる")]
    [SerializeField]private bool enemyHit =false;//敵に当たる
    [Header("羊を連れて地上に戻る")]
    [SerializeField] private bool returnConditions = false;//羊を連れてマンホールに戻る
    [SerializeField] SheepTake sheepTake;
    [SerializeField] SheepController sheepController;

    [SerializeField]private bool SceneTransition = false;
    public TMP_Text message;
    //GetComponent<SheepTake>()=null

    private void Start()
    {

    }
    //private SheepController sheepController;

    private void Update()
    {
        if(sheepController != null)
        {
            if (sheepController.isAccompany)
            {
                message.text = "入ったマンホールに戻る";//テキストの表示
                findSheep = true;
            }
            else
            {
                message.text = "羊を見つける";
            }

            if (sheepController.isChase==false)
            {
                message.text = "はぐれた";
            }

            if (sheepTake != null)
            {
                if (sheepTake.isGoal)
                {
                    message.text = "羊を見つけてから戻ろう";
                }
            }
        }

        //if(sheepController != null)
        //{
        //    if (sheepController.isAccompany == false)
        //    {
        //        if(sheepTake != null)
        //        {
        //            if (sheepTake.isGoal)
        //            {
        //                message.text = "羊を見つけてから戻ろう";
        //            }
        //        }
        //    }
        //}
    }

    //private void FindSheep()
    //{
    //    if (TryGetComponent(out SheepController sheepController) && sheepController.isChase)
    //    {
    //        findSheep = true;
    //    }
    //}

    //private void AppearanceEnemy()
    //{
    //    if (TryGetComponent(out EnemyGenerator enemyGenerator) && enemyGenerator.isEnemyEnemy)
    //    {
    //        appearanceEnemy = true;
    //    }
    //}

    //private void EnemyHit()
    //{
    //    if(TryGetComponent(out PlayerController playerController)&& playerController.playerDeath)
    //    {
    //        enemyHit = true;
    //    }
    //}

    //private void ReturnConditions()
    //{
    //    if(TryGetComponent(out SheepTake sheep)&& sheep.isGoal)
    //    {
    //        returnConditions = true;
    //    }
        
    //}
}
