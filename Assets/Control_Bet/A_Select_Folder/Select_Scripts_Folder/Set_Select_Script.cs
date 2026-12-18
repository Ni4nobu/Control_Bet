using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
public class Set_Select_Script : MonoBehaviour
{

    public Player_Script Player_Script;

    public TMP_Text MAP0_text;     //MAPボタン0テキスト
    public TMP_Text MAP1_text;     //MAPボタン1テキスト
    public TMP_Text MAP2_text;     //MAPボタン2テキスト

    public Point_Script Point_Script_obj;


    //------------------ポイント---------------------------
    public float Betting_Point;//賭けているポイント
    public int Reword_Random_0;//報酬ポイントをランダムに決めたポイントMAP0用
    public int Reword_Random_1;//報酬ポイントをランダムに決めたポイントMAP1用
    public int Reword_Random_2;//報酬ポイントをランダムに決めたポイントMAP2用

    public int Reword_Point_Set0 = 0;
    public int Reword_Point_Set1 = 0;
    public int Reword_Point_Set2 = 0;

    //--------------------目標-----------------------------
    //目的をランダムにする
    public int Random_Objective0 = 0;
    public int Random_Objective1 = 0;
    public int Random_Objective2 = 0;

    //表示用
    public string Objective_View0;
    public string Objective_View1;
    public string Objective_View2;

    //------------------------------------------------------

    //-------------------マップ-----------------------------

    //マップの抽選用
    public int Random_Map_0 = 0;
    public int Random_Map_1 = 0;
    public int Random_Map_2 = 0;

    //表示用
    public string Map_View0;
    public string Map_View1;
    public string Map_View2;

    //-------------------------------------------------------

    //倍率を保存
    public float num0;

    //--------------------MAPシーン保存-------------------
    [SerializeField] private string Game_Scene; //山
    [SerializeField] private string Game_Scene1;//山(夜)
    [SerializeField] private string Game_Scene2;//村
    [SerializeField] private string Game_Scene3;//森


    //[SerializeField] private string Game_Scene4;//






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Audio_Script.instance.Audio_Bottan_BGM_1();
        
        
        Coin_Script.Coin_num = 0;

        //カーソル設定
        Cursor.visible = true;//マウスを表示
        //Cursor.visible = false;//マウスを非表示

        //カーソル操作
        //Cursor.lockState = CursorLockMode.None;//好きなように動かせる
        Cursor.lockState = CursorLockMode.Confined;//ウィンドウ内でのみ動かす
        //Cursor.lockState = CursorLockMode.Locked;//カーソルを動かさない状態にする


        //ここで報酬をランダムに決める
        Reword_Random_0 = (int)Random.Range(500.0f, 1501.0f);
        Reword_Random_1 = (int)Random.Range(500.0f, 1501.0f);
        Reword_Random_2 = (int)Random.Range(500.0f, 1501.0f);

        //目標をランダムに決める
        Random_Objective0 = (int)Random.Range(1.0f, 5.0f);
        Random_Objective1 = (int)Random.Range(1.0f, 5.0f);
       // Random_Objective0 = 3;

        Random_Objective2 = (int)Random.Range(1.0f, 5.0f);
        //マップをランダムに抽選する
      //  Random_Map_0 = 4;
        Random_Map_0 = (int)Random.Range(1.0f, 5.0f);
        Random_Map_1 = (int)Random.Range(1.0f, 5.0f);
        Random_Map_2 = (int)Random.Range(1.0f, 5.0f);
    }

    // Update is called once per frame
    void Update()
    {
        //ESCを押したとき
        if (Input.GetKey(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;//好きなように動かせる
            //ゲーム終了
            Application.Quit();
        }
        
        Betting_Point = (float)Point_Script_obj.Point_Bet;
        Game_Map_Coose();
        Game_Objective();
        Game_Map_Point();
        Game_MAP_Custom();
        
    }
    public void On_Click_Start_Button_Game_0()
    {
        //SEを鳴らして移動
        StartCoroutine(SE_On_Click_Start_Button_Game_0());// コルーチンの起動
    }
    public void On_Click_Start_Button_Game_1()
    {
        //SEを鳴らして移動
        StartCoroutine(SE_On_Click_Start_Button_Game_1());// コルーチンの起動
    }
    public void On_Click_Start_Button_Game_2()
    {
        //SEを鳴らして移動
        StartCoroutine(SE_On_Click_Start_Button_Game_2());// コルーチンの起動
    }

    //ステージのマップを選択
    public void Game_Map_Coose()
    {
        //一枚目
        switch (Random_Map_0)
        {
            case 1:
                Map_View0 = "森";
                break;
            case 2:
                Map_View0 = "山(夜)";
                break;
            case 3:
                Map_View0 = "村";
                break;
            case 4:
                Map_View0 = "山";
                break;
        default:
                Map_View0 = "エラー";
                break;
        }
        //二枚目
        switch (Random_Map_1)
        {
            case 1:
                Map_View1 = "森";
                break;
            case 2:
                Map_View1 = "山(夜)";
                break;
            case 3:
                Map_View1 = "村";
                break;
            case 4:
                Map_View1 = "山";
                break;
            default:
                Map_View1 = "エラー";
                break;
        }
        //三枚目
        switch (Random_Map_2)
        {
            case 1:
                Map_View2 = "森";
                break;
            case 2:
                Map_View2 = "山(夜)";
                break;
            case 3:
                Map_View2 = "村";
                break;
            case 4:
                Map_View2 = "山";
                break;
            default:
                Map_View2 = "エラー";
                break;
        }
    }

    //ステージの目標
    public void Game_Objective()
    {
        //1枚目
        if(Random_Objective0 == 1)
        {
            Objective_View0 = "生存";
        }
        else if (Random_Objective0 == 2)
        {
            Objective_View0 = "脱出";
        }
        else if (Random_Objective0 == 3)
        {
            Objective_View0 = "移動";
        }
        else if (Random_Objective0 == 4)
        {
            Objective_View0 = "コイン";
        }
        else
        {
            Objective_View0 = "エラー";
        }

        //2枚目
        if (Random_Objective1 == 1)
        {
            Objective_View1 = "生存";
        }
        else if (Random_Objective1 == 2)
        {
            Objective_View1 = "脱出";
        }
        else if (Random_Objective1 == 3)
        {
            Objective_View1 = "移動";
        }
        else if (Random_Objective1 == 4)
        {
            Objective_View1 = "コイン";
        }
        else
        {
            Objective_View1 = "エラー";
        }

        //三枚目
        if (Random_Objective2 == 1)
        {
            Objective_View2 = "生存";
        }
        else if (Random_Objective2 == 2)
        {
            Objective_View2 = "脱出";
        }
        else if (Random_Objective2 == 3)
        {
            Objective_View2 = "移動";
        }
        else if (Random_Objective2 == 4)
        {
            Objective_View2 = "コイン";
        }
        else
        {
            Objective_View2 = "エラー";
        }
    }

    //ステージの報酬を決める
    public void Game_Map_Point()
    {
        Betting_Point = Betting_Point / 1000.0f;//ここで賭けたポイントを小数点にする

        //報酬倍率
        num0 = Reword_Random_0 * Betting_Point;
    }

    //ステージの内容を表示する
    public void Game_MAP_Custom()
    {
        //報酬ポイントを計算して出す
        int Reword_Point_Display0 = Reword_Random_0 + (int)num0 + Point_Script_obj.Point_Bet;
        int Reword_Point_Display1 = Reword_Random_1 + (int)num0 + Point_Script_obj.Point_Bet;
        int Reword_Point_Display2 = Reword_Random_2 + (int)num0 + Point_Script_obj.Point_Bet;

        //表示中のポイントをセット
        Reword_Point_Set0 = Reword_Point_Display0;
        Reword_Point_Set1 = Reword_Point_Display1;
        Reword_Point_Set2 = Reword_Point_Display2;
        MAP0_text.text = "ステージ："+ Map_View0 + "\r\n目標：" + Objective_View0 + "\r\n報酬：" + Reword_Point_Display0 + "P";
        MAP1_text.text = "ステージ："+ Map_View1 + "\r\n目標：" + Objective_View1 + "\r\n報酬：" + Reword_Point_Display1 + "P";
        MAP2_text.text = "ステージ："+ Map_View2 + "\r\n目標：" + Objective_View2 + "\r\n報酬：" + Reword_Point_Display2 + "P";
    }


    //-------------------------------コルーチン-------------------------------------
    private IEnumerator SE_On_Click_Start_Button_Game_0()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_1();
        yield return new WaitForSeconds(0.5f);

        if (Player_Script.Player_Hp > 0)
        {
            //ゲームシーンへ移動する
            Point_Script.Point_Bet_Set = Reword_Point_Set0 - Point_Script_obj.Point_Bet;
            //目標
            if (Random_Objective0 == 1)
            {
                //生存
                Map_Check_Script.timer_Check = true;//タイマー起動

                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Distance_Move_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective0 == 2)
            {
                //脱出
                Map_Check_Script.Goal_Check = true;//ゴール起動

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Distance_Move_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective0 == 3)
            {
                //移動
                Map_Check_Script.Distance_Move_Check = true;//距離起動

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective0 == 4)
            {
                //コイン
                Map_Check_Script.Coin_Check = true;//コインを配置

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Distance_Move_Check = false;

                Debug.Log("コイン起動");
            }

            //マップ移動
            //switch (Random_Map_0)
            //{
            //    case 1:
            //        Debug.Log("シーン"+ Map_View0);//森
            //        SceneManager.LoadScene(Game_Scene3);
            //        Cursor.visible = false;//マウスを非表示
            //        Debug.Log("シーン移動");
            //        break;
            //    case 2:
            //        Debug.Log("シーン" + Map_View0);//山（夜）
            //        SceneManager.LoadScene(Game_Scene1);
            //        Cursor.visible = false;//マウスを非表示
            //        Debug.Log("シーン移動");
            //        break;
            //    case 3:
            //        Debug.Log("シーン" + Map_View0);//村
            //        SceneManager.LoadScene(Game_Scene2);
            //        Cursor.visible = false;//マウスを非表示
            //        Debug.Log("シーン移動");
            //        break;
            //    case 4:
            //        Debug.Log("シーン" + Map_View0);//山
            //        SceneManager.LoadScene(Game_Scene);
            //        Cursor.visible = false;//マウスを非表示
            //        Debug.Log("シーン移動");
            //        break;
            //    default:
            //        Debug.Log("シーン" + Map_View0);//エラー　山シーンに切り替え
            //        SceneManager.LoadScene(Game_Scene);
            //        Cursor.visible = false;//マウスを非表示
            //        Debug.Log("シーン移動");
            //        break;
            //}
            SceneManager.LoadScene(Game_Scene);
            Cursor.visible = false;//マウスを非表示
            Debug.Log("シーン移動");
        }
    }

    private IEnumerator SE_On_Click_Start_Button_Game_1()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_1();
        yield return new WaitForSeconds(0.5f);

        if (Player_Script.Player_Hp > 0)
        {
            //ゲームシーンへ移動する
            Point_Script.Point_Bet_Set = Reword_Point_Set1 - Point_Script_obj.Point_Bet;

            //目標
            if (Random_Objective1 == 1)
            {
                //生存
                Map_Check_Script.timer_Check = true;//タイマー起動

                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Distance_Move_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective1 == 2)
            {
                //脱出
                Map_Check_Script.Goal_Check = true;//ゴール起動

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Distance_Move_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective1 == 3)
            {
                //移動
                Map_Check_Script.Distance_Move_Check = true;//距離起動

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective1 == 4)
            {
                //コイン
                Map_Check_Script.Coin_Check = true;//コインを配置

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Distance_Move_Check = false;

                Debug.Log("コイン起動");
            }
            SceneManager.LoadScene(Game_Scene);
            Cursor.visible = false;//マウスを非表示
            Debug.Log("シーン移動");
        }
    }

    private IEnumerator SE_On_Click_Start_Button_Game_2()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_1();
        yield return new WaitForSeconds(0.5f);

        if (Player_Script.Player_Hp > 0)
        {
            //ゲームシーンへ移動する
            Point_Script.Point_Bet_Set = Reword_Point_Set2 - Point_Script_obj.Point_Bet;
            //目標
            if (Random_Objective2 == 1)
            {
                //生存
                Map_Check_Script.timer_Check = true;//タイマー起動

                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Distance_Move_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective2 == 2)
            {
                //脱出
                Map_Check_Script.Goal_Check = true;//ゴール起動

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Distance_Move_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective2 == 3)
            {
                //移動
                Map_Check_Script.Distance_Move_Check = true;//距離起動

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Coin_Check = false;
            }
            else if (Random_Objective2 == 4)
            {
                //コイン
                Map_Check_Script.Coin_Check = true;//コインを配置

                Map_Check_Script.timer_Check = false;
                Map_Check_Script.Goal_Check = false;
                Map_Check_Script.Distance_Move_Check = false;

                Debug.Log("コイン起動");
            }
            SceneManager.LoadScene(Game_Scene);
            Cursor.visible = false;//マウスを非表示
            Debug.Log("シーン移動");
        }
    }


}
