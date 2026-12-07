using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Timer_Script : MonoBehaviour
{
    public TMP_Text Timer_text;

    public TMP_Text Time_Teach_text;

    public float elapsedTime;

    public float remainingTime;

    public bool Timer_Start =false;

    public int Timer_Teach_num = 0;

    //public Point_Script point_script_obj = FindAnyObjectByType<Point_Script>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //オブジェクトを非アクティブ
        Timer_text.gameObject.SetActive(false);//時間
        Time_Teach_text.gameObject.SetActive(false);//目標
        Timer_Start = false;
        remainingTime = 60*1+1;

        Timer_Teach_num = (int)remainingTime;

        Timer_Teach_num = (Timer_Teach_num - 1) / 60;
        // = 10 + 1;
    }

    // Update is called once per frame
    void Update()
    {
        if(Map_Check_Script.timer_Check == true)
        {
            Debug.Log("タイマースタート");
            Timer_Start = true;
        }
        //カウントUP
        //elapsedTime += Time.deltaTime;
        //int minutes = Mathf.FloorToInt(elapsedTime / 60);
        //int seconds = Mathf.FloorToInt(elapsedTime % 60);
        //Timer_text.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        if(Timer_Start == true)
        {
            //オブジェクトをアクティブ
            Timer_text.gameObject.SetActive(true);
            Time_Teach_text.gameObject.SetActive(true);//目標
            //カウントDown
            if (remainingTime > 0)
            {
                remainingTime -= Time.deltaTime;

                if (remainingTime <= 0)
                {
                    Debug.Log("タイマー0");
                    remainingTime = 0;

                    // タイマーが0になったら赤にする
                    Timer_text.color = Color.red;

                    //マップをクリアした判定
                    Map_Check_Script.Cliar_Check = true;
                    //オブジェクトを非アクティブ
                    Timer_text.gameObject.SetActive(false);
                    Time_Teach_text.gameObject.SetActive(false);//目標
                    Timer_Start = false;
                }
            }
        }
        

        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        Timer_text.text = string.Format("{0}:{1:00}", minutes, seconds);
        Time_Teach_text.text = Timer_Teach_num+"分間生き延びて";
    }
}
