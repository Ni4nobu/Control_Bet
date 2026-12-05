using System.Collections;
using UnityEngine;

public class Goal_Script : MonoBehaviour
{
    public bool Goal_Start = false;//ゴールオブジェクトの使用状態

    public bool Goal_Get = false;//ゴールオブジェクトに触れたか

    public bool Goal_Finished = false;//ゴールした

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //初期化
        gameObject.SetActive(true);//表示
        Goal_Start = false;//使ってない状態
    }

    // Update is called once per frame
    void Update()
    {
        if (Map_Check_Script.Goal_Check == true)
        {
            gameObject.SetActive(true);
            Goal_Start = true;//使ってる状態
        }
        else if (Map_Check_Script.Goal_Check == false)
        {
            //オブジェクトを非アクティブ
            gameObject.SetActive(false);
        }

        //ゴールを使ってるか
        if (Goal_Start == true)
        {
            //ゴールしたか
            if (Goal_Finished == true)
            {
                Goal_Start = false;
                Goal_Get = false;
                Map_Check_Script.Goal_Check = true;
            }
        }
    }

    //プレイヤーが触れたら起動
    public void Goal_Touch()
    {
        if (Goal_Get == false)
        {
            Debug.Log("取得");
            Goal_Get = true;//ゴールに触れた
            Goal_Finished = true;
            StartCoroutine(SE_Goal());// コルーチンの起動
        }
        else
        {
            Debug.Log("取得済み");
        }

    }

    //ゴール処理
    private IEnumerator SE_Goal()
    {
        Debug.Log("ゴール");
        Audio_SE_Script.instance.Audio_Bottan_SE_10();
        yield return new WaitForSeconds(0.2f);

        //ゴールしたか
        if (Goal_Finished == true)
        {
            Debug.Log("シーン移動");
            Goal_Start = false;
            Goal_Get = false;
            Map_Check_Script.Cliar_Check = true;
        }
        Destroy(gameObject);
        //yield return new WaitForSeconds(0.0f);
    }
}
