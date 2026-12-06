using TMPro;
using UnityEngine;

public class Goal_Text_Script : MonoBehaviour
{
    public TMP_Text Goal_Text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Goal_Text.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (Map_Check_Script.Goal_Check == true)
        {
            Goal_Text.gameObject.SetActive(true);

            //Goal_Text.text = "クリアまで残り枚";
        }
        else if (Map_Check_Script.Goal_Check == false)
        {
            //オブジェクトを非アクティブ
            Goal_Text.gameObject.SetActive(false);
        }
    }
}
