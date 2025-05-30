using UnityEngine;
using TMPro;

public class UnderGroundGameManager:MonoBehaviour
{
    //ƒRƒ“ƒ|[ƒlƒ“ƒg‚É“o˜^
    [Header("—r‚ğŒ©‚Â‚¯‚é")]
    [SerializeField]private bool findSheep=false;//—r‚ğŒ©‚Â‚¯‚½‚ç
    [Header("“G‚ªoŒ»")]
    [SerializeField]private bool appearanceEnemy = false;//“G‚ªoŒ»
    [Header("“G‚É“–‚½‚é")]
    [SerializeField]private bool enemyHit =false;//“G‚É“–‚½‚é
    [Header("—r‚ğ˜A‚ê‚Ä’nã‚É–ß‚é")]
    [SerializeField] private bool returnConditions = false;//—r‚ğ˜A‚ê‚Äƒ}ƒ“ƒz[ƒ‹‚É–ß‚é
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
                message.text = "“ü‚Á‚½ƒ}ƒ“ƒz[ƒ‹‚É–ß‚é";
                findSheep = true;
            }
            else
            {
                message.text = "—r‚ğŒ©‚Â‚¯‚é";
            }

            if (sheepTake != null)
            {
                if (sheepTake.isGoal)
                {
                    message.text = "—r‚ğŒ©‚Â‚¯‚Ä‚©‚ç–ß‚ë‚¤";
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
        //                message.text = "—r‚ğŒ©‚Â‚¯‚Ä‚©‚ç–ß‚ë‚¤";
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
