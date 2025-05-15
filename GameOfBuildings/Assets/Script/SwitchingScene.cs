using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchingScene:MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("SewerScene");
        }
    }
}
