using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Point_Script : MonoBehaviour
{
    public static Point_Script instance;
    [SerializeField] private string Clear_Scene;//クリアシーン
    public TMP_Text Point_text;         //テキスト
    public Slider PointSlider;          //スライダー
    public TMP_Text Clear_Point_Text;   //目標ポイント

    public TMP_Text Possession_Point_text;//所持ポイントのテキスト

    public static int Point = 1000;//現在のポイントの最大
    public int Point_Bet = 0;//使用するポイント

    public int Objective_Point = 0;//ゲームクリアに必要なポイント

    public static int Point_Bet_Set = 0;//クリア時に渡すポイント

    public int Save_Point = 0;//ポイント保存

    public int Division_Point = 0;//分割したポイント

    public static int Step_num = 0;//今何段階にいるか

    //コマンド
    public int C_C_num = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //初期配布ポイント
        // Point = 1000;
        Step_num = 0;
        PointSlider.maxValue = Point;           //最大値
        PointSlider.minValue = 0;               //最低値
        PointSlider.value = Point / 2;          //初期位置

        Objective_Point = 100000;//目標ポイントを設定
    }

    // Update is called once per frame
    void Update()
    {
        PointSlider.maxValue = Point;           //最大値
        Point_Bet = (int)PointSlider.value;     //UIの値を反映
       
        Point_text.text = Point_Bet + "P";//賭けたポイントをテキストで表示
       
        Clear_Point_Text.text = "必要POINT:" + Objective_Point.ToString("N0") + "P";//目標ポイントを表示

        Possession_Point_text.text = "所持POINT:"+ Point.ToString("N0") + "P";//所持しているポイントを表示

        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Point += 10000;
        //    C_C_num = 1 ; 
        //}
        if (Input.GetKeyDown(KeyCode.A) && C_C_num == 9)
        {
            Point += 10000;
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.B) && C_C_num == 8)
        {
            C_C_num = 9;
        }
        else if (Input.anyKeyDown && C_C_num == 8)
        {
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) && C_C_num == 7)
        {
            C_C_num = 8;
        }
        else if (Input.anyKeyDown && C_C_num == 7)
        {
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) && C_C_num == 6)
        {
            C_C_num = 7;
        }
        else if (Input.anyKeyDown && C_C_num == 6)
        {
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) && C_C_num == 5)
        {
            C_C_num = 6;
        }
        else if (Input.anyKeyDown && C_C_num == 5)
        {
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow) && C_C_num == 4)
        {
            C_C_num = 5;
        }
        else if (Input.anyKeyDown && C_C_num == 4)
        {
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) && C_C_num == 3)
        {
            C_C_num = 4;
        }
        else if (Input.anyKeyDown && C_C_num == 3)
        {
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.DownArrow) && C_C_num == 2)
        {
            C_C_num = 3;
        }
        else if (Input.anyKeyDown && C_C_num == 2)
        {
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.UpArrow) && C_C_num == 1)
        {
            C_C_num = 2;
        }
        else if (Input.anyKeyDown && C_C_num == 1)
        {
            C_C_num = 0;
        }
        if (Input.GetKeyDown(KeyCode.UpArrow) && C_C_num == 0)
        {
            C_C_num = 1;
        }
        
        
        
        //-------------分割------------------

        Save_Point = Point;
        //ポイントを10分割し今何段階にいるのかチェック
        Division_Point = (Point_Bet * 10 + Save_Point) / Save_Point - 1;

        //a = 10000 b = 5000
        //x = (b * 10 + a) / a - 1

        //多ければ最大に設定
        if(Division_Point >=10)
        {
            Division_Point = 10;
        }
        //賭けたポイントが分割ポイントの1分割上になるたびデバフ
        switch (Division_Point)
        {
            case 0:
                Step_num = 0;
               // Debug.Log(Division_Point + "段階");
                break;
            case 1:
                Step_num = 1;
               // Debug.Log(Division_Point + "段階");
                break;
            case 2:
                Step_num = 2;
               // Debug.Log(Division_Point + "段階");
                break;
            case 3:
                Step_num = 3;
              //  Debug.Log(Division_Point + "段階");
                break;
            case 4:
                Step_num = 4;
              //  Debug.Log(Division_Point + "段階");
                break;
            case 5:
                Step_num = 5;
               // Debug.Log(Division_Point + "段階");
                break;
            case 6:
                Step_num = 6;
              //  Debug.Log(Division_Point + "段階");
                break;
            case 7:
                Step_num = 7;
               // Debug.Log(Division_Point + "段階");
                break;
            case 8:
                Step_num = 8;
              //  Debug.Log(Division_Point + "段階");
                break;
            case 9:
                Step_num = 9;
              //  Debug.Log(Division_Point + "段階");
                break;
            case 10:
                Step_num = 10;
              //  Debug.Log(Division_Point + "段階");
                break;
        }
        

        if (Point >= Objective_Point)//ポイントが目標ポイントを超えるとクリア
        {
            
            SceneManager.LoadScene(Clear_Scene);//クリアシーンへ移動する
            Cursor.visible = true;//マウスを表示
            
            Debug.Log("シーン移動");
        }
    }
    void Awake()
    {
        instance = this;
    }
    //ステージクリア時にポイントを増やす
    public void Stage_Clear_Bet_Point()
    {
        //ポイントに賭けたポイント分増やす
        Point += Point_Bet_Set;
        Debug.Log("ポイント付与");
    }
    public void Start_Set_Point()
    {
        //ポイントも初期化
        Point = 0;
        Point_Bet_Set = 0;
        Debug.Log("ポイント初期化");
    }
}
