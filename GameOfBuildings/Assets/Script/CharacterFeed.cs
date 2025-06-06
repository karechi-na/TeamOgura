using System.Collections;
using UnityEngine;
using TMPro;

public class CharacterFeed: MonoBehaviour
{
    [Header("表示させる会話を受け取る")]
    [SerializeField] private TalkScriptableObject talkScriptableObject = null;

    [Header("会話のUI")]
    [SerializeField] private TextMeshProUGUI talk = null;

    [Header("ゲームマネージャー")]
    [SerializeField] private GameManager gameManager = null;

    [Header("文字配列に変換した文字列を入力")]
    public char[] stringConversion = null;

    //コルーチン格納中
    private Coroutine waitCor;

    //文字配列の大きさを受け取る変数
    private int charArrayLength = 0;

    //文字配列を表示仕切ったかを判断する際のカウント変数
    private int count = 0;

    //何個目のセリフが表示されているかを判断するための変数
    private int talkCount = 0;

    //待機秒数
    private float waitSecond = 0.0f;

    //全表示出力
    private bool isSkipping = false;

    //改行させる回数
    private int isLooping = 0;

    void Start()
    {
        talkCount = Singleton.instance.nextTalkStart;

        //文字列を文字配列に変換
        stringConversion = talkScriptableObject.conversationGroup[talkCount].ToCharArray();

        //文字配列の要素数を取得
        charArrayLength = stringConversion.Length;

        //待機時間
        waitSecond = 0.1f;

        //コルーチン
        waitCor = StartCoroutine(ShowConversation());


    }

    private void Update()
    {
        //文字表示中に左クリックされたら全表示するように変える
        if (Input.GetMouseButtonDown(0))
        {
            //trueに切り替えると全表示
            isSkipping = true;
        }

    }

    private IEnumerator ShowConversation()
    {
        while (true)
        {
            //文字配列の大きさ分回す
            if (count < charArrayLength)
            {
                //文字表示中
                if (isSkipping)
                {
                    //for文で回して一気に表示
                    for (int i = count; i < charArrayLength; i++) 
                    {
                        //一文字表示
                        talk.text += stringConversion[i];
                    }
                    //文字配列の大きさを代入して表示後の処理に移る
                    count = charArrayLength;
                    yield return null;
                }
                else
                {
                    //一文字表示
                    talk.text += stringConversion[count];

                    //次の文字に進む
                    count++;

                    //waitForSecond秒待つ
                    yield return new WaitForSeconds(waitSecond);
                }
            }
            //文字表示後
            else
            {
                yield return null;

                //左クリック
                if (Input.GetMouseButtonDown(0))
                {
                    //次の文が全表示されるのを防ぐif文
                    if (isSkipping)
                    {
                        //falseにし次の文の全表示を防ぐ
                        isSkipping = false;

                        //表示する文字を一文字目に戻す
                        count = 0;

                        //次の文に進む
                        talkCount++;

                        //スクリプタブルオブジェクト内の配列の要素数分回したら終了
                        if (talkCount >= gameManager.talkSetActive)
                        {
                            gameManager.isTalkProgress = true;
                            yield break; // 終了
                        }

                        //新しく次の文字列を文字配列に変換
                        stringConversion = talkScriptableObject.conversationGroup[talkCount].ToCharArray();

                        //要素数を取得
                        charArrayLength = stringConversion.Length;

                        //TMPを初期化
                        talk.text = "";

                        //待機
                        yield return new WaitForSeconds(0.5f); // 少し待つ
                    }
                }
            }
        }
    }
}
