using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Title_BackScript : MonoBehaviour
{
    [SerializeField] private string Titlele_Scene_name;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

    public void OnClick_Game_Title_Go_Button()
    {
        //SEを鳴らす
        StartCoroutine(Title_Go_SE());// コルーチンの起動
        
    }

    // コルーチン
    private IEnumerator Title_Go_SE()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_1();
        yield return new WaitForSeconds(0.5f);
        //シーンを移動
        //シーンを移動する
        SceneManager.LoadScene(Titlele_Scene_name);
        Debug.Log("タイトルシーン移動");
    }

}
