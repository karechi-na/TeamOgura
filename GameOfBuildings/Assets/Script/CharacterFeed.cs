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

    private float waitSecond = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stringConversion = talkScriptableObject.conversationGroup[talkCount].ToCharArray();
        charArrayLength = stringConversion.Length;
        waitSecond = 0.1f;

    }

    // Update is called once per frame
    void Update()
    {
        Conversation();

        ConversationSET();
    }
   
    /// <summary>
    /// 待機しまぁぁす
    /// </summary>
    /// <returns></returns>
    private IEnumerator WaitCor()
    {
        yield return new WaitForSeconds(waitSecond);
    }

    /// <summary>
    /// 文字を一文字ずつ表示
    /// </summary>
    private void Conversation()
    {
        talk.text = stringConversion[0].ToString();
        waitCor = StartCoroutine(WaitCor());


        //会話の表示が終わった時の処理
        count ++;
        if(count == charArrayLength)
        {
            talkCount++;

            //左クリックしたときに次の会話に進めるための処理
            ConversationCrogression();
        }
    }

    /// <summary>
    /// 左クリック押下時に次の会話に進める
    /// </summary>
    public void ConversationCrogression()
    {
        if (Input.GetMouseButton(0))
        {
            StopCoroutine(WaitCor());
            talk = null;
            waitSecond = 0.1f;
        }
    }

    /// <summary>
    /// 左クリックをしたときに会話の表示されていない部分を全部表示する
    /// </summary>
    private void ConversationSET()
    {
        
        if (Input.GetMouseButton(0))
        {
            waitSecond = 0.0f;
        }
    }
}
