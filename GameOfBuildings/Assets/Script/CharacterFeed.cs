using System.Collections;
using UnityEngine;
using TMPro;

public class CharacterFeed: MonoBehaviour
{
    [Header("表示させる会話を受け取る")]
    [SerializeField] private TalkScriptableObject talkScriptableObject = null;

    [Header("会話のUI")]
    [SerializeField] private TextMeshProUGUI talk = null;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //void Start()
    //{
    //    //文字列を文字配列に変換
    //    stringConversion = talkScriptableObject.conversationGroup[talkCount].ToCharArray();
    //    //文字配列要素数を数える
    //    charArrayLength = stringConversion.Length;
    //    //待機秒数の基本値を設定
    //    waitSecond = 0.1f;

    //}

    //// Update is called once per frame
    //void Update()
    //{
    //    Conversation();

    //    waitCor = StartCoroutine(WaitCor());

    //    ConversationSET();
    //}

    ///// <summary>
    ///// 待機しまぁぁす
    ///// </summary>
    ///// <returns></returns>
    //private IEnumerator WaitCor()
    //{
    //    yield return new WaitForSeconds(waitSecond);
    //}

    ///// <summary>
    ///// 文字を一文字ずつ表示
    ///// </summary>
    //private void Conversation()
    //{
    //    talk.text = stringConversion[count].ToString();

    //    Debug.Log(stringConversion[count]);




    //    //会話の表示が終わった時の処理
    //    count ++;
    //    if(count == charArrayLength)
    //    {
    //        count = 0;
    //        talkCount++;

    //        //左クリックしたときに次の会話に進めるための処理
    //        ConversationCrogression();
    //        stringConversion = talkScriptableObject.conversationGroup[talkCount].ToCharArray();

    //        charArrayLength = stringConversion.Length;
    //    }
    //}

    ///// <summary>
    ///// 左クリック押下時に次の会話に進める
    ///// </summary>
    //public void ConversationCrogression()
    //{
    //    if (Input.GetMouseButton(0))
    //    {
    //        StopCoroutine(WaitCor());
    //        talk = null;
    //        waitSecond = 0.1f;
    //    }
    //}

    ///// <summary>
    ///// 左クリックをしたときに会話の表示されていない部分を全部表示する
    ///// </summary>
    //private void ConversationSET()
    //{

    //    if (Input.GetMouseButton(0))
    //    {
    //        //待機時間をなくすことですべてを一気に表示
    //        waitSecond = 0.0f;
    //    }
    //}

    void Start()
    {
        //文字列を文字配列に変換
        stringConversion = talkScriptableObject.conversationGroup[talkCount].ToCharArray();

        //文字配列の要素数を取得
        charArrayLength = stringConversion.Length;

        //待機時間
        waitSecond = 0.1f;

        //コルーチン
        waitCor = StartCoroutine(ShowConversation());
    }

    private IEnumerator ShowConversation()
    {
        while (true)
        {
            if (count < charArrayLength)
            {
                //一文字表示
                talk.text += stringConversion[count];

                //Debug.Log(stringConversion[count]);
                //次の文字に進む
                count++;

                //waitForSecond秒待つ
                yield return new WaitForSeconds(waitSecond);
            }
            else
            {
                yield return null;

                //左クリック
                if (Input.GetMouseButtonDown(0))
                {
                    //表示する文字を一文字目に戻す
                    count = 0;

                    //次の文に進む
                    talkCount++;

                    //スクリプタブルオブジェクト内の配列の要素数分回したら終了
                    if (talkCount >= talkScriptableObject.conversationGroup.Length)
                    {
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
