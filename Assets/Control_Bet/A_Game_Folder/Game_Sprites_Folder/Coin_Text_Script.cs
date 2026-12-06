using TMPro;
using UnityEngine;

public class Coin_Text_Script : MonoBehaviour
{
    public TMP_Text Coin_text;

    public int Coin_Display = 0;
    public int Coin_Seek_Display = 0;//クリアに必要な枚数
    public int Coin_Need_Display = 0;//持っている数

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        Coin_text.gameObject.SetActive(true);
        Coin_Display = 0;
        Coin_Seek_Display = 0;
        Coin_Need_Display = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (Map_Check_Script.Coin_Check == true)
        {
            Coin_text.gameObject.SetActive(true);
           
            Coin_Seek_Display =Coin_Script.Coin_Required;//求めてるコインの数
            Coin_Need_Display = Coin_Script.Coin_num;//持っているコインの数

            Coin_Display = Coin_Seek_Display - Coin_Need_Display;//表示する数
            if(Coin_Display <= 0)
            {
                Coin_Display = 0;
            }
            Coin_text.text = "クリアまで残り" + Coin_Display + "枚";
        }
        else if (Map_Check_Script.Coin_Check == false)
        {
            //オブジェクトを非アクティブ
            Coin_text.gameObject.SetActive(false);
        }
    }
}
