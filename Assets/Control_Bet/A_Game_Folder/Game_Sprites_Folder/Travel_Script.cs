using TMPro;
using UnityEngine;

public class Travel_Script : MonoBehaviour
{
    //残り距離表示TMP
    public TMP_Text Travel_Text;

    //プレイヤーのオブジェクトを獲得
    public GameObject Player_Obj;

    //プレイヤーの位置
    public float Player_Old_Pos_x;//古い位置
    public float Player_New_Pos_x;//新しい位置

    public int Rest_Distance = 0;//ステージをクリアする残りの距離
    public int Rest_Display = 0;//移動距離表示
    public int Move_Distance = 0;//進んだ距離


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Player_Old_Pos_x = Player_Obj.transform.position.x;//開始時古い位置にプレイヤーの位置を入れる
        Travel_Text.gameObject.SetActive(true);
        Rest_Distance = 1000;//この距離を移動する
        Rest_Display = 0;
        Move_Distance = 0;//進んだ距離
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Map_Check_Script.Distance_Move_Check == true)
        {
            Travel_Text.gameObject.SetActive(true);

            if (Count_Down_Script.Game_Starting == false)
            {
                Travel_Text.text = "クリアまで残り" + Rest_Distance.ToString("N0") + "ｍ";
            }
                
            if (Count_Down_Script.Game_Starting == true)
            {
                Player_New_Pos_x = Player_Obj.transform.position.x;//プレイヤーの新しい位置を取得


                //プレイヤーが移動したか
                if (Player_New_Pos_x > Player_Old_Pos_x)//古い位置より新しい位置の方が大きければ
                {
                    Move_Distance++;//増やす
                    //Debug.Log("現在の進んだ" + Move_Distance);
                }

                Rest_Display = Rest_Distance - Move_Distance;//残りの距離を計算

                if (Rest_Display <= 0)//残りの距離が0以下ならクリアした
                {
                    Rest_Display = 0;
                    //マップをクリアした判定
                    Map_Check_Script.Cliar_Check = true;
                    Debug.Log("クリア");
                }
                Travel_Text.text = "クリアまで残り" + Rest_Display.ToString("N0") + "ｍ";

                //進んだので新しい位置を古い位置にする
                Player_Old_Pos_x = Player_New_Pos_x;
            }
            
        }
        else if (Map_Check_Script.Distance_Move_Check == false)
        {
            //オブジェクトを非アクティブ
            Travel_Text.gameObject.SetActive(false);
        }
    }
}
