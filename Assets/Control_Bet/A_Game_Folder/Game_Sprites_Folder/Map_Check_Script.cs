using System.Collections;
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

    public bool clear_on = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cliar_Check = false;
    }

    // Update is called once per frame
    void Update()
    {
        //クリアしたら
        if (Cliar_Check == true && clear_on == false)
        {
            //セレクトシーンへ移動する
            clear_on = true;
            StartCoroutine(SE_Map_Clear());// コルーチンの起動
            
        }
        else 
        {
            return;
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
    private IEnumerator SE_Map_Clear()
    {
        // "Block"タグがついたすべてのオブジェクトを取得
        GameObject[] objects = GameObject.FindGameObjectsWithTag("Enemy_tag");

        // 各オブジェクトを削除
        foreach (GameObject obj in objects)
        {
            Destroy(obj);
        }
        Audio_Script.instance.Audio_Bottan_MAP_BGM_Stop();
        Debug.Log("クリア処理");
        Audio_SE_Script.instance.Audio_Bottan_SE_12();
        
        yield return new WaitForSeconds(4.2f);
        Debug.Log("曲を流した");

        Point_Script.instance.Stage_Clear_Bet_Point();
        SceneManager.LoadScene(Map_Select_Scene);
        Cliar_Check = false;
        clear_on = false;
        Debug.Log("クリア処理を終了");
    }
}
