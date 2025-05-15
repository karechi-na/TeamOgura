using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleToGameScene : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void OnClicck()
    {
        Debug.Log("‰Ÿ‚³‚ê‚Ä‚é‚£‚£‚£");
        SceneManager.LoadScene("ChihiroDemoScene");
    }
}
