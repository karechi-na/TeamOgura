using UnityEngine;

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

    [SerializeField]private bool SceneTransition = false;

    //private SheepController sheepController;

    private void Update()
    {
        

    }

    private void FindSheep()
    {
        if (TryGetComponent(out SheepController sheepController) && sheepController.isChase)
        {
            findSheep = true;
        }
    }

    private void AppearanceEnemy()
    {
        if (TryGetComponent(out EnemyGenerator enemyGenerator) && enemyGenerator.isEnemyEnemy)
        {
            appearanceEnemy = true;
        }
    }

    private void EnemyHit()
    {
        if(TryGetComponent(out PlayerController playerController)&& playerController.playerDeath)
        {
            enemyHit = true;
        }
    }

    private void ReturnConditions()
    {
        if(TryGetComponent(out SheepTake sheep)&& sheep.isGoal)
        {
            returnConditions = true;
        }
        
    }
}
