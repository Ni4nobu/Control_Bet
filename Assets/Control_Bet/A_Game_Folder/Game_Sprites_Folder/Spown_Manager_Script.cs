using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Spown_Manager_Script : MonoBehaviour
{
    public static Spown_Manager_Script instance;//インスタンス

    //プレイヤー
   　public Transform Player;

    //敵の情報クラス
    public class Enemy_Information
    {
        //エネミーオブジェクト
        public GameObject Enemy;

        //スポーン位置
        public Transform Spown_Pos;

        //生成した敵用
        public GameObject Enemy_Create_Obj;

        //敵を出現したか
        public bool Enemy_Spowned = false;
    }

    //敵のリスト
    public List<Enemy_Information> Enemy_List = new List<Enemy_Information>();


    //出現する距離
    public float Spown_Dis = 100.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //プレイヤー取得
        Player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {

        //リストの中身分調べる
        for (int i = 0; i < 1; i++)
        {
            Enemy_Information enemy = Enemy_List[i];
            //プレイヤーと作成した敵の距離
            float dis = Vector3.Distance(enemy.Spown_Pos.transform.position, Player.transform.position);
            //プレイヤーの距離が近くなったら出現させる
            if (dis <= Spown_Dis)
            {
                //作成するエネミーにOBJ情報、位置を与え生成
                enemy.Enemy_Create_Obj = Instantiate(enemy.Enemy, enemy.Spown_Pos.transform.position, Quaternion.identity, transform);//エネミーをオブジェクトの位置に設定し出す


                Debug.Log("エネミーのスポーン");//出現した
                enemy.Enemy_Spowned = true;//出現した敵を連続して出せなくする
            }
        }
        

        {
            
        }
    }
    public void ReSpown()//再出現
    {
        for (int i = 0; i < 1; i++)
        {
            Enemy_Information enemy = Enemy_List[i];
            enemy.Enemy_Spowned = false;//敵がスポーンできるようにする
        }
            
    }

    void Awake()
    {
        instance = this;
    }
}
