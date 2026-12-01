using System.Collections;
using UnityEngine;

public class Coin_Script : MonoBehaviour
{

    public static Coin_Script instance;//インスタンス

    public bool Coin_Starting = false;//コインを使用する状況か判断

    public int Coin_num = 0;//コインの取得枚数

    public int Coin_Required = 0;//コインを何枚とるか

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(true);

        Coin_Starting = false;

        Coin_num = 0;
        Coin_Required = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (Map_Check_Script.Coin_Check == true)
        {
            Debug.Log("コインスタート");
            Coin_Starting = true;
        }
        if (Map_Check_Script.Coin_Check == false)
        {
            //オブジェクトを非アクティブ
            gameObject.SetActive(false);
        }
        if (Coin_Starting == true)
        {
            
            if(Coin_num >= Coin_Required)
            {
                Map_Check_Script.Cliar_Check = true;
                Coin_Starting = false;
            }
        }
    }
    void Awake()
    {
        instance = this;
    }
    public void Coin_Get()
    {
        StartCoroutine(SE_Maner());// コルーチンの起動
        
    }
    //コインをとる
    private IEnumerator SE_Maner()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_10();
        yield return new WaitForSeconds(0.3f);
        Coin_num += 1;
        Destroy(this.gameObject);

    }
}
