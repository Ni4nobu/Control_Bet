using UnityEngine;
using UnityEngine.SceneManagement;

public class Map_Check_Script : MonoBehaviour
{

    [SerializeField] private string Map_Select_Scene;

    public static bool Cliar_Check = false;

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
}
