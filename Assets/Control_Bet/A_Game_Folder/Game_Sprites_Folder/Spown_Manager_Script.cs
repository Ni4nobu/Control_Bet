using UnityEngine;

public class Spown_Manager_Script : MonoBehaviour
{
    public static Spown_Manager_Script instance;//インスタンス

    //プレイヤー
   　public Transform Player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //プレイヤー取得
        Player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        //プレイヤーとの距離
        float dis = Vector3.Distance(transform.position, Player.transform.position);

        {
            //プレイヤーの距離が近くなったら出現させる
            if (dis <= 100.0f)
            {
                //Instantiate(Enemy, transform.position, Quaternion.identity, transform);//エネミーをオブジェクトの位置に設定し出す


                Debug.Log("エネミーのスポーン");//出現した
            }
        }
    }
    public void ReSpown()//再出現
    {

    }

    void Awake()
    {
        instance = this;
    }
}
