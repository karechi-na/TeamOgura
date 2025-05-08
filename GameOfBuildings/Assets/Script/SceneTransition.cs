using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : SingletonMonoBehaviour<SceneTransition>
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //タイトルからゲーム画面さ行くだ
        //if ()
        //{
        //    SceneManager.LoadScene("");
        //}

        //クリアし、会話が終わったらシーン遷移
        //if ()
        //{
        //    SceneManager.LoadScene("");
        //}

        //クリア画面からタイトルさ行くだ
        if (Input.anyKeyDown)
        {
            SceneManager.LoadScene("");
        }
    }
}