using UnityEngine;
using UnityEngine.SceneManagement;

public class Map_Check_Script : MonoBehaviour
{
    public static Map_Check_Script instance;//インスタンス
    [SerializeField] private string Map_Select_Scene;//セレクトシーン読み込み

    public static bool Cliar_Check = false;//クリアチェッカー

    public static bool timer_Check = false;//タイマーの状態

    public static bool Goal_Check = false;//脱出の状態

    public static bool Distance_Move_Check = false;//距離の状態

    public static bool Coin_Check = false;//コインの状態

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cliar_Check = false;
    }

    // Update is called once per frame
    void Update()
    {
        //クリアしたら
        if (Cliar_Check == true)
        {
            //セレクトシーンへ移動する
            Point_Script.instance.Stage_Clear_Bet_Point();
            SceneManager.LoadScene(Map_Select_Scene);
            Cliar_Check = false;
        }
        
    }
    void Awake()
    {
        instance = this;
    }

    //初期化
    public void State_Back()
    {
        Cliar_Check = false;
        timer_Check = false;
        Goal_Check = false;
        Distance_Move_Check = false;
        Coin_Check = false;
    }
}
