using UnityEngine;

public class Spown_Script : MonoBehaviour
{
    public static Spown_Script instance;//インスタンス

    //プレイヤー
   　public Transform Player;

    //エネミー
    public GameObject Enemy;

    //出現したか
    public bool Enemy_Spawned = false;

    public bool Spown_Ok = false;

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

        if(Spown_Ok == true)
        {
            Enemy_Spawned = false;
            Spown_Ok = false;
        }

        //すでに出現したら
        if (Enemy_Spawned == true)
        {
            //何もしない
            return;
        }

        
        
        //プレイヤーの距離が近くなったら出現させる
        if(dis <= 100.0f)
        {
            Instantiate(Enemy, transform.position, Quaternion.identity);
            //出現した
            Enemy_Spawned = true;
            Debug.Log("エネミーのスポーン");
        }
    
    
    }

    public void Spown_try()//再出現
    {
        Spown_Ok = true;
    }

    void Awake()
    {
        instance = this;
    }
}
