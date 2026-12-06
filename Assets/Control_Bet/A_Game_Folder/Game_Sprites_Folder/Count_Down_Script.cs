using UnityEngine;
using TMPro;
using System.Collections;
//ゲーム開始時に時間を止めてカウントダウンするプログラム

public class Count_Down_Script : MonoBehaviour
{

    //オブジェクト
    [SerializeField, Header("オブジェクト")]
    public GameObject Count_Panel;
    public TMP_Text Count3_text;
    public TMP_Text Count2_text;
    public TMP_Text Count1_text;
    public TMP_Text Count0_text;

    public bool Count_Doown_3 = false;
    public bool Count_Doown_2 = false;
    public bool Count_Doown_1 = false;
    public bool Count_Doown_Go = false;

    //ゲームの時間を進める用
    public bool Game_Start_on = false;//ゲームを動かす
    public static bool Game_Starting = false;//ゲームが動いた

    //タイマー
    [SerializeField, Header("タイマー")]
    public float Timer_Count = 0.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Game_Starting = false;//ゲームはスタートしてない

        Count_Doown_3 = false;
        Count_Doown_2 = false;
        Count_Doown_1 = false;
        Count_Doown_Go = false;
        //時間停止
        Time.timeScale = 0;

        //初期化
        Game_Start_on = false;

        //確認パネルを表示
        Count_Panel.SetActive(true);
        Debug.Log("カウントパネルon");

        //オブジェクトをアクティブ
        Count3_text.gameObject.SetActive(true);

        //オブジェクトを非アクティブ
        Count2_text.gameObject.SetActive(false);
        Count1_text.gameObject.SetActive(false);
        Count0_text.gameObject.SetActive(false);

        //タイマー初期化
        Timer_Count = 0.0f;

        StartCoroutine(SE_3_Count());// コルーチンの起動
    }

    // Update is called once per frame
    void Update()
    {
        //停止中
        if ((Game_Start_on == false))
        {
            Timer_Count += Time.unscaledDeltaTime;

            //2
            if (Timer_Count > 1.0f && Count_Doown_2 == false)
            {
                //SEを鳴らす
                StartCoroutine(SE_2_Count());// コルーチンの起動
                Count3_text.gameObject.SetActive(false);
                Count2_text.gameObject.SetActive(true);
                Count_Doown_2 = true;
            }
            //1
            if (Timer_Count > 2.0f && Count_Doown_1 == false)
            {
                StartCoroutine(SE_1_Count());// コルーチンの起動
                Count2_text.gameObject.SetActive(false);
                Count1_text.gameObject.SetActive(true);
                Count_Doown_1 = true;
            }
            //Go
            if (Timer_Count > 3.0f && Count_Doown_Go == false)
            {
                StartCoroutine(SE_Go_Count());// コルーチンの起動
                Count1_text.gameObject.SetActive(false);
                Count0_text.gameObject.SetActive(true);
                Count_Doown_Go = true;
            }
            //ゲームスタート
            if (Timer_Count > 4.0f)
            {
                
                Count0_text.gameObject.SetActive(false);
                Game_Start_on = true;
                Debug.Log("カウントパネルoff");
            }
        }
        
        //ゲームを動かす
        if (Game_Start_on == true && Game_Starting ==false)
        {
            //確認パネルを非表示
            Count_Panel.SetActive(false);
            
            //ゲーム時間を正常に
            Time.timeScale = 1;
            Debug.Log("時間戻す" + Time.timeScale);
            
            Game_Starting = true;
            

        }
        
    }

    private IEnumerator SE_3_Count()
    {
        if(Count_Doown_3 == false)
        {
            Audio_SE_Script.instance.Audio_Bottan_SE_4();
            yield return new WaitForSeconds(0.3f);
        }
        
    }
    private IEnumerator SE_2_Count()
    {
        if (Count_Doown_2 == false)
        {
            Audio_SE_Script.instance.Audio_Bottan_SE_4();
            yield return new WaitForSeconds(0.3f);
        }
    }
    private IEnumerator SE_1_Count()
    {
        if (Count_Doown_1 == false)
        {
            Audio_SE_Script.instance.Audio_Bottan_SE_4();
            yield return new WaitForSeconds(0.3f);
        }
    }
    private IEnumerator SE_Go_Count()
    {
        if (Count_Doown_Go == false)
        {
            Audio_SE_Script.instance.Audio_Bottan_SE_5();
            yield return new WaitForSeconds(0.3f);

            //目標：移動音楽
            if (Map_Check_Script.Distance_Move_Check == true)
            {
                Audio_Script.instance.Audio_Bottan_BGM_4();
            }
            //目標：時間音楽
            else if (Map_Check_Script.timer_Check == true)
            {
                Audio_Script.instance.Audio_Bottan_BGM_5();
            }
            //目標：コイン音楽
            else if (Map_Check_Script.Coin_Check == true)
            {
                Audio_Script.instance.Audio_Bottan_BGM_6();
            }
            //目標：ゴール音楽
            else if (Map_Check_Script.Goal_Check == true)
            {
                Audio_Script.instance.Audio_Bottan_BGM_7();
            }
            //どれでもない
            else 
            {
                Debug.Log("エラ－：目標がない");
                Audio_Script.instance.Audio_Bottan_BGM_4();
            }

        }
    }
}
