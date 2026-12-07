using UnityEngine;

public class Spown_Script : MonoBehaviour
{
    public static Spown_Script instance;//インスタンス

    //Transform[] childs;         // 子のTransformを取得する配列の変数

    //プレイヤー
   　public Transform Player;

    //エネミー
    public GameObject Enemy;

    //出現したか
    public bool Enemy_Spawned = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //プレイヤー取得
        Player = GameObject.FindGameObjectWithTag("Player").transform;

        Enemy_Spawned = false;
    }

    // Update is called once per frame
    void Update()
    {
        //プレイヤーとの距離
        float dis = Vector3.Distance(transform.position, Player.transform.position);


        //すでに出現したら
        if (Enemy_Spawned == false)
        {
            //プレイヤーの距離が近くなったら出現させる
            if (dis <= 100.0f)
            {
                Instantiate(Enemy, transform.position, Quaternion.identity, transform);//エネミーをオブジェクトの位置に設定し出す
                                                                            
                Enemy_Spawned = true;

                Debug.Log("エネミーのスポーン");//出現した
            }
        }

    }

    public void Spown_try()//再出現
    {

    }

    void Awake()
    {
        instance = this;
    }
}
