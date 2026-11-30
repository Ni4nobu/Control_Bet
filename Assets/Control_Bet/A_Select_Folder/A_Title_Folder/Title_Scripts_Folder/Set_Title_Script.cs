using UnityEngine;
using UnityEngine.SceneManagement;


//タイトルのみで機能する
public class Set_Title_Script : MonoBehaviour
{

    [SerializeField] private string Titleload_Scene;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //初期化
        Point_Script.instance.Start_Set_Point();//ポイント初期化
        Map_Check_Script.instance.State_Back();//マップの目標の初期化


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
    public void OnClickStartButton()
    {
        //シーンを移動する
        SceneManager.LoadScene(Titleload_Scene);
        Debug.Log("シーン移動");
    }

}
