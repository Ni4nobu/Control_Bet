using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game_End_Script : MonoBehaviour
{

    public GameObject EndPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //確認パネルを非表示
         EndPanel.SetActive(false);
        Debug.Log("パネルoff");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //ゲーム終了パネルを出す
    public void Confirmation()
    {
        //SEを鳴らす
        StartCoroutine(Confirmation_SE());// コルーチンの起動
        
    }

    //ゲームを続ける
    public void ContinueGame1()
    {
        //SEを鳴らす
        StartCoroutine(ContinueGame1_SE());// コルーチンの起動
        
    }
    public void EndGame()
    {
        //SEを鳴らす
        StartCoroutine(EndGame_SE());// コルーチンの起動
        
    }
    // ---------------------コルーチン--------------------------
    private IEnumerator EndGame_SE()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_1();
        yield return new WaitForSeconds(0.5f);
        //ゲーム終了
        Cursor.lockState = CursorLockMode.None;//好きなように動かせる
        Application.Quit();
        Debug.Log("Yes_ゲーム終了");
    }

    private IEnumerator ContinueGame1_SE()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_2();
        yield return new WaitForSeconds(0.5f);
        
        //パネル非表示
        EndPanel.SetActive(false);
        Debug.Log("No_パネルoff");
    }

    private IEnumerator Confirmation_SE()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_1();
        yield return new WaitForSeconds(0.5f);

        //パネル表示
        EndPanel.SetActive(true);
        Debug.Log("パネルon");
    }
}
