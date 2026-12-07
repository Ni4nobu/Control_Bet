using System.Collections;
using TMPro;
using UnityEngine;

public class Coin_Script : MonoBehaviour
{
    
    //public static Coin_Script instance;//インスタンス

    public bool Coin_Starting = false;//コインを使用する状況か判断

    public static int Coin_num = 0;//コインの取得枚数

    public static int Coin_Required = 100;//コインを何枚とるか

    public bool Coin_One_Get = false;//コインの連続入手を止める

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //初期化
        gameObject.SetActive(true);

        Coin_Starting = false;
        Coin_One_Get = false;
        //Coin_num = 0;
        ////必要コイン数初期化
        //Coin_Required = 2;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Map_Check_Script.Coin_Check == true)
        {
            
            Coin_Starting = true;
            gameObject.SetActive(true);
        }
        else if (Map_Check_Script.Coin_Check == false)
        {
            //オブジェクトを非アクティブ
            gameObject.SetActive(false);
        }
        if (Coin_Starting == true)
        {
            
            //コインが目標数を超えたら　マップクリア
            if(Coin_num >= Coin_Required)
            {
                Coin_Starting = false;
                Map_Check_Script.Cliar_Check = true;
            }
        }
    }
    void Awake()
    {
        //instance = this;
    }

    //プレイヤーが触れたら起動
    public void Coin_Get()
    {
        if (Coin_One_Get == false)
        {
            Debug.Log("取得");
            Coin_One_Get = true;
            StartCoroutine(SE_Maner());// コルーチンの起動
        }
        else
        {
            Debug.Log("取得済み");
        }

    }

    //100コイン
    public void Coin_Get_Hundred()
    {
        if (Coin_One_Get == false)
        {
            Debug.Log("取得");
            Coin_One_Get = true;
            StartCoroutine(SE_Maner_Hundred());// コルーチンの起動
        }
        else
        {
            Debug.Log("取得済み");
        }

    }
    //コインをとる
    private IEnumerator SE_Maner()
    {
        Debug.Log("コインゲット");
        Audio_SE_Script.instance.Audio_Bottan_SE_10();
        yield return new WaitForSeconds(0.2f);
        Coin_num += 1;
        
        Debug.Log("コイン:" + Coin_num);
        
        //Coin_One_Get = false;
        //コインが目標数を超えたら　マップクリア
        if (Coin_num >= Coin_Required)
        {
            Coin_Starting = false;
            Map_Check_Script.Cliar_Check = true;
        }
        Coin_One_Get = false;
        Destroy(gameObject);
        //Destroy(this.gameObject);
        //yield return new WaitForSeconds(0.0f);
    }
    //100コイン
    private IEnumerator SE_Maner_Hundred()
    {
        Debug.Log("コインゲット");
        Audio_SE_Script.instance.Audio_Bottan_SE_10();
        yield return new WaitForSeconds(0.2f);
        Coin_num += 100;
        
        Debug.Log("コイン:" + Coin_num);
        
        //yield return null;
        //コインが目標数を超えたら　マップクリア
        if (Coin_num >= Coin_Required)
        {
            Coin_Starting = false;
            Map_Check_Script.Cliar_Check = true;
        }
        Coin_One_Get = false;
        Destroy(gameObject);
        //yield return new WaitForSeconds(0.0f);
    }
}
