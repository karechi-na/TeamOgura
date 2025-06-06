using UnityEngine;
using UnityEngine.SceneManagement;

public class SheepTake : MonoBehaviour
{
    [SerializeField] private SheepController sheepController;
    [SerializeField] public bool isGoal = false;
    //public bool retun = false;

    private void Update()
    {
        if (isGoal && sheepController.isChase)
        {
            Singleton.instance.retun = true;
            SceneManager.LoadScene("BuildingsScene");
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("hit");
            isGoal = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isGoal = false;
        }
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    if (collision.gameObject.CompareTag("Player"))//プレイヤーに当たったら
    //    {
    //        Debug.Log("クリア１");
    //        //羊が付いてきている状態なら
    //        if(TryGetComponent<SheepController>(out SheepController sheepController))
    //        {
    //            Debug.Log("クリア2");
    //            if (sheepController.isAccompany)
    //            {
    //                Debug.Log("クリア3");//反応なし
    //                SceneManager.LoadScene("BuildingsScene");
    //            }
    //            //Debug.Log("クリア2");//反応なし
    //            //SceneManager.LoadScene("BuildingsScene");
    //        }

    //    }
    //}
}
