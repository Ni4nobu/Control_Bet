using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

//タイトルのみで機能する
public class Set_Title_Script : MonoBehaviour
{

    [SerializeField] private string Titleload_Scene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Audio_Script.instance.Audio_Bottan_BGM_0();
        //初期化
        //Point_Script.instance.Start_Set_Point();//ポイント初期化
        //Map_Check_Script.instance.State_Back();//マップの目標の初期化


        // ポイント初期化
        Point_Script.Point = 1000;
        Point_Script.Point_Bet_Set = 0;

        // マップ状態初期化
        Map_Check_Script.Cliar_Check = false;
        Map_Check_Script.timer_Check = false;
        Map_Check_Script.Goal_Check = false;
        Map_Check_Script.Distance_Move_Check = false;
        Map_Check_Script.Coin_Check = false;

        //カーソル設定
        Cursor.visible = true;//マウスを表示
        //Cursor.visible = false;//マウスを非表示

        //カーソル操作
        //Cursor.lockState = CursorLockMode.None;//好きなように動かせる
        Cursor.lockState = CursorLockMode.Confined;//ウィンドウ内でのみ動かす
        //Cursor.lockState = CursorLockMode.Locked;//カーソルを動かさない状態にする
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
    }

    //タイトルからセレクトシーンを移動する
    public void OnClickStartButton()
    {
        
        //SEを鳴らす
        StartCoroutine(Scene_Move_SE());// コルーチンの起動
    }

    // コルーチン
    private IEnumerator Scene_Move_SE()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_1();
        
        yield return new WaitForSeconds(0.5f);
        //シーンを移動
       // Fade_Controller_Script.instance.FadeOut();
        SceneManager.LoadScene(Titleload_Scene);
        
        Debug.Log("セレクトシーン移動");
    }

}
