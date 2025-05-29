using UnityEngine;

public class UnderGroundGameManager:MonoBehaviour
{
    //ƒRƒ“ƒ|[ƒlƒ“ƒg‚É“o˜^
    [SerializeField]private bool findSheep=false;//—r‚ğŒ©‚Â‚¯‚½‚ç
    [SerializeField]private bool appearanceEnemy = false;//“G‚ªoŒ»
    [SerializeField]private bool enemyHit =false;//“G‚É“–‚½‚é
    [SerializeField] private bool returnConditions = false;//—r‚ğ˜A‚ê‚Äƒ}ƒ“ƒz[ƒ‹‚É–ß‚é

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
        returnConditions = true;
    }
}
