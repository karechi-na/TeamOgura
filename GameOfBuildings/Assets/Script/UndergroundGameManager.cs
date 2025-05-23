using UnityEngine;

public class UnderGroundGameManager:MonoBehaviour
{
    //コンポーネントに登録
    [SerializeField]private bool findSheep=false;
    [SerializeField]private bool AppearanceEnemy = false;
    [SerializeField]private bool EnemyHit =false;
    [SerializeField] private bool returnConditions = false;

    [SerializeField]private bool SceneTransition = false;

    private SheepController sheepController;

    private void Update()
    {
        //if(TryGetComponent(out SheepController sheepController) && sheepController.isChase)
        //{

        //}

    }
}
