using UnityEngine;

public class Spown_Script : MonoBehaviour
{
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
        //すでに出現したら
        if(Enemy_Spawned ==true)
        {
            //何もしない
            return;
        }

        //プレイヤーとの距離
        float dis = Vector3.Distance(transform.position,Player.transform.position);
        
        //プレイヤーの距離が近くなったら出現させる
        if(dis <= 100.0f)
        {
            Instantiate(Enemy, transform.position, Quaternion.identity);
            //出現した
            Enemy_Spawned = true;
        }
    
    
    }
}
