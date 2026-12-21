using System.Collections;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem.XR;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//プレイヤーを操作するプログラム
public class Player_Script : MonoBehaviour
{
    
    //HPを購入するスクリプト
    public HP_Buy_Script HP_Buy_Script_Obj;
    //キャラクターコントローラー
    private CharacterController controller;
    
    //カメラ
    Camera Camera_Player_Limmit;

    //シーン
    [SerializeField] private string Select_Scene;

    //加速スライダー
    public Slider Boost_Slider;

    //速度
    private Vector3 velocity;

    //プレイヤーの位置
    private Vector3 Player_Pos;

    //プレイヤーの体力
    public int Player_Hp;

    //食らうダメージ量
    public int Damage = 0;
    

    //プレイヤーの大きさ
    public float Player_Height = 0.0f;
    public bool Dead_on = false;//死亡状態

    public int Debuff_Step = 0;

    public bool Debuff_set = false;

    //------移動-------
    [SerializeField, Header("移動")]
    public bool pMove = false;//移動可能状態

    public float Move_Speed = 0.0f;//速度
    public float Max_Speed = 100.0f;//速度制限

    public float Y_Limitto = 5.0f;//ｙ軸制限

    //----------------

    //------無敵時間------

    [SerializeField, Header("無敵時間")]
    private float _invincibleDuration = 2.0f;
    //無敵用タイマー
    public float Unrivaled_Timer = 0.0f;

    //無敵状態
    public bool Unrivaled_State = false;

    //点滅間隔
    [SerializeField, Header("点滅間隔")]
    private float _blinkInterval = 0.1f;

    private SpriteRenderer _spriteRenderer;
    private Color _defaultColor;
    //--------------------

    //SE
    public bool SE_Right_One_push = false;//ボタンの状態

    //--------プレイヤーの加速--------

    public float Boost_Timer = 0.0f;//加速タイマー

    public float Boost_Cool_Timer = 0.0f;//クールタイマー

    public float Boost_Timer_Limmit = 0.0f;//加速時間

    public float Boost_Cool_Timer_Limmit = 0.0f;//クールタイム時間


    public bool Boost_Start = false;//加速する

    public bool Boost_Cool_Start = false;//クールタイムを開始する

    private Vector3 _initialPosition; // 初期位置

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //カメラの情報を取得
        Camera_Player_Limmit = Camera.main;


        //初期化
        pMove = true;
        Dead_on = false;
        //キャラクターコントローラーの情報を取得
        controller = GetComponent<CharacterController>();

        //現在の位置
        Vector3 Player_Pos = transform.position;

        //プレイヤーのサイズを取得
        Player_Height = controller.bounds.extents.y;

        Player_Hp = HP_Buy_Script_Obj.Player_Script.Player_Hp;

        Debuff_Step = Point_Script.Step_num;
        Debug.Log(Debuff_Step + "段階目");

        _initialPosition = gameObject.transform.position;

        //--------------加速スライダー設定-----------------
        Boost_Slider.maxValue = 100;//上限
        Boost_Slider.minValue = 0;//下限
        Boost_Slider.value = Boost_Slider.maxValue;//最初どこまで貯まってるか
    }

    // Update is called once per frame
    void Update()
    {
        //プレイヤーの移動を0
        Vector3 move = Vector3.zero;

        //カメラの描画の上情報

        Vector3 Screen_Up_Limmit = 
            Camera_Player_Limmit.ViewportToWorldPoint(new Vector3(0.5f, 1, 
            Camera_Player_Limmit.WorldToScreenPoint(transform.position).z));

        //カメラの描画の下情報
        Vector3 Screen_Down_Limmit =
            Camera_Player_Limmit.ViewportToWorldPoint(new Vector3(0.5f, 0,
            Camera_Player_Limmit.WorldToScreenPoint(transform.position).z));

        //死亡中は処理をしない
        if (Dead_on == true)
        {
            return;
        }

        //クリア時も処理しない
        if(Map_Check_Script.Cliar_Check == true)
        {
            return;
        }

        if(Debuff_set == true)
        {
            switch (Debuff_Step)//プレイヤーに段階的にデバフを与える
            {
                case 0:
                    //デバフなし
                    Move_Speed = 10.0f;//速度
                    Damage = 1;
                    break;
                case 1:
                    Move_Speed = 9.5f;//速度
                    Damage = 1;
                    break;
                case 2:
                    Move_Speed = 9.0f;//速度
                    Damage = 1;
                    break;
                case 3:
                    Move_Speed = 8.5f;//速度
                    Damage = 2;
                    break;
                case 4:
                    Move_Speed = 8.0f;//速度
                    Damage = 2;
                    break;
                case 5:
                    Move_Speed = 7.5f;//速度
                    Damage = 2;
                    break;
                case 6:
                    Move_Speed = 7.0f;//速度
                    Damage = 3;
                    break;
                case 7:
                    Move_Speed = 6.5f;//速度
                    Damage = 3;
                    break;
                case 8:
                    Move_Speed = 6.0f;//速度
                    Damage = 3;
                    break;
                case 9:
                    Move_Speed = 4.0f;//速度
                    Damage = 3;
                    break;
                case 10:
                    Move_Speed = 4.0f;//速度
                    Damage = 4;
                    break;
            }
            //Debug.Log("速度" + Move_Speed);
        }
        else if (Debuff_set == false)
        {
            Move_Speed = 11.0f;//速度
        }

            //移動処理
            if (pMove == true)
        {
            // Debug.Log("プレイヤー移動可能");

            //前進する速度の上限を超えないようにする
            if (Move_Speed < Max_Speed)
            {
                //Move_Speed = 10.0f;
                //常にプレイヤーを右方向へ力を加える
                move = transform.right * Move_Speed;
            }

            // プレイヤーに上方向へ力を加える左クリック
            if (Input.GetKey(KeyCode.Mouse0))
            {
                //上昇させる
                velocity.y = 5.0f;
                //Debug.Log("プレイヤー上昇 : " + velocity.y);
            }
            else
            {
                //重力
                velocity.y = -5.0f;  // 地面に押し付ける

            }
            //右クリック スピードアップ
            if (Input.GetKey(KeyCode.Mouse1))
            {
                //ボタンを一度をしたら終わるまで押しても無効
                if (SE_Right_One_push == false)
                {
                    SE_Right_One_push = true;//クールタイム開始
                    Debug.Log("加速起動");
                    Boost_Start = true;//加速開始
                    StartCoroutine(SE_Speed());// コルーチンの起動
                    Boost_Timer_Limmit = 3.0f;
                    Boost_Timer = Boost_Timer_Limmit;
                }
            }

            if(Boost_Start == false)//通常
            {
                Debuff_set = true;//デバフをつける
            }
            else if (Boost_Start == true)//加速中
            {
                //デバフ効果をなくす
                Debuff_set = false;
                velocity.y = 0.0f;
            }
            //中クリック メニューを開く
            if (Input.GetKey(KeyCode.Mouse2))
            {
                //StartCoroutine(SE_Menu());// コルーチンの起動
            }
        }

        //ブースト起動時タイマーを起動
        if (Boost_Start == true)
        {
            
           
            Boost_Slider.maxValue = Boost_Timer_Limmit;//スライダーの上限を時間の上限と同じにする
            //Debug.Log("加速する");
            Boost_Timer -= Time.deltaTime;

            Boost_Slider.value = Boost_Timer;//同期させる
            if (Boost_Timer <= 0.0f)//タイマーがリミットを超えたらクールタイムを起動する
            {
                Debug.Log("加速タイム終了");
                Boost_Slider.value = 0;
                Boost_Start = false;//加速終了
                Boost_Cool_Start = true;//クールタイム起動
                Boost_Timer = 0.0f;//タイマーの初期化
            }
        }
        if(Boost_Cool_Start == true)//クールタイム
        {
           
            Boost_Cool_Timer_Limmit = 5.0f;
            Boost_Slider.maxValue = Boost_Cool_Timer_Limmit;//スライダーの上限を時間の上限と同じにする
            //Debug.Log("クールタイムスタート");
            Boost_Cool_Timer += Time.deltaTime;
            
            Boost_Slider.value = Boost_Cool_Timer;//同期させる
            if (Boost_Cool_Timer >= Boost_Cool_Timer_Limmit)
            {
                StartCoroutine(SE_Cool_End());//クールタイム終了SE
                Boost_Slider.value = 100;
                Debug.Log("クールタイム終了");
                Boost_Cool_Start = false;
                SE_Right_One_push = false;//クールタイム終了
                Boost_Cool_Timer = 0.0f;//タイマーの初期化
            }
        }

        //ESCを押したとき
        if (Input.GetKey(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;//好きなように動かせる
           // Time.timeScale = 0;                    //ゲーム時間を停止

            //ゲーム終了
            Application.Quit();
        }
        //実行
        //if (Input.GetKey(KeyCode.Mouse1))
        //{

        //}

        //-----------移動実行-------------

        //上下に動かす
        move.y = velocity.y;
        
        controller.Move(move * Time.deltaTime);

        //--------------------------------

        //-----------移動制限-------------
        Player_Pos = transform.position;

        //上方向の画面外にプレイヤーを出さないようにする
        if (Player_Pos.y + Player_Height > Screen_Up_Limmit.y)
        {
            //留める
            Player_Pos.y = Screen_Up_Limmit.y - Player_Height;
        }
        //下方向の画面外にプレイヤーを出さないようにする
        if (Player_Pos.y - Player_Height < Screen_Down_Limmit.y)
        {
            //留める
            Player_Pos.y = Screen_Down_Limmit.y + Player_Height;
        }

        transform.position = Player_Pos;

        //--------------------------------

       


        //-------------無敵---------------
        if (Unrivaled_State == true)
        {
            Debug.Log("無敵状態開始");
            // 内部時刻を経過させる
            Unrivaled_Timer += Time.deltaTime;
            velocity.y = 0.0f;
            //---------点滅-----------

            //-------------------------

            //無敵時間用タイマー
            if (Unrivaled_Timer >= _invincibleDuration)
            {
                //解除
                Unrivaled_State = false;//通常状態
                Debug.Log("無敵解除");
            }
        }

        //--------------------------------
    }
    private void Awake()
    {
        // _spriteRenderer = GetComponent<SpriteRenderer>();

        //_spriteRendererの取得
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        //敵衝突
        if (hit.gameObject.CompareTag("Enemy_tag")|| hit.gameObject.CompareTag("Hard_Enemy_tag"))
        {
            Debug.Log("プレイヤー：敵と接触");

            //無敵状態ならダメージを受けない
            if(Unrivaled_State == true)
            {
                
                return;
            }
            
            //体力があれば
            else if (Player_Hp > 0 && Unrivaled_State == false && Dead_on == false)
            {

                Debug.Log("体力減った");
                //HPを減らす
                if (hit.gameObject.CompareTag("Enemy_tag"))
                {
                    HP_Attack(1);
                }
                else if (hit.gameObject.CompareTag("Hard_Enemy_tag"))
                {
                    HP_Attack(2);
                }
                //敵オブジェクトを消す
                Destroy(hit.gameObject);
                if (Player_Hp <= 0)
                {
                    //体力がなければ死亡
                    Player_Hp = 0;
                    Dead_on = true;
                    
                }
                else
                {
                    StartCoroutine(SE_damage());// コルーチンの起動
                    //無敵時間初期化
                    Unrivaled_Timer = 0.0f;
                    Unrivaled_State = true;//無敵状態

                    StartCoroutine(Unrivaled());//点滅開始
                }
            }
            //死亡
            if (Player_Hp <= 0 && Dead_on == true)
            {
                
                Debug.Log("死亡");
                velocity.y = 0.0f;
                pMove = false;
                StartCoroutine(SE_Player_Dead());// コルーチンの起動
                
            }

        }

        
    }
    private void OnTriggerEnter(Collider other)
    {
        Coin_Script coin_Script_obj = other.GetComponentInChildren<Coin_Script>();
        Goal_Script goal_Script_obj = other.GetComponentInChildren<Goal_Script>();
        //---------------------コイン衝突-------------------

        //1コイン
        if (other.gameObject.CompareTag("Coin_tag"))
        {

            Debug.Log("プレイヤー：コイン1と接触");
            //Coin_Script.instance.Coin_Get();
            coin_Script_obj.Coin_Get();
            //Destroy(other.gameObject);

        }
        //100コイン
        if (other.gameObject.CompareTag("Coin_hundred_tag"))
        {

            Debug.Log("プレイヤー：コイン100と接触");
            //Coin_Script.instance.Coin_Get_Hundred();
            coin_Script_obj.Coin_Get_Hundred();
            //Destroy(other.gameObject);

        }

        //---------------------------------------------------------

        //----------------ゴール------------------------------------
        if (other.gameObject.CompareTag("Goal_tag"))
        {

            Debug.Log("プレイヤー：ゴールと接触");
            goal_Script_obj.Goal_Touch();
        }

        //-----------------マップの端--------------------------
        if (other.gameObject.CompareTag("Stage_Back_tag"))
        {

            Debug.Log("プレイヤー：マップの端に当たる");
            // controller.enabled = false;
            //初期位置に戻す
            //velocity = Vector3.zero;

            //Vector3 Back_Pos = _initialPosition - transform.position;

            //controller.Move(Back_Pos);

            HP_Buy_Script_Obj.Player_Script.Player_Hp = Player_Hp;//HPは減らしたまま

            SceneManager.LoadScene
                (
                SceneManager.GetActiveScene().name
                );
            //Spown_Script.instance.Spown_try();
            //Spown_Manager_Script.instance.ReSpown();
            Debug.Log("プレイヤーを初期位置に戻した");
        }
    }
    public int HP_Attack(int hp)
    {
        Player_Hp -= hp * Damage;
        return 0;
    }

    private IEnumerator Unrivaled()
    {
        //if (Dead_on == false)
        {
            Debug.Log("IEnumerator Unrivaled開始");
            // 経過時間が設定した無敵時間を超えるまで点滅処理を繰り返す
            while (Unrivaled_State)
            {
                //移動不可
                //controller.enabled = false;
                pMove = false;
                _spriteRenderer.enabled = false;
                Debug.Log("_spriteRenderer.enabled = false;");
                // 設定した点滅間隔だけ処理を待つ
                yield return new WaitForSeconds(_blinkInterval);

                _spriteRenderer.enabled = true;
                Debug.Log("_spriteRenderer.enabled = true;");
                // 再び設定した点滅間隔だけ処理を待つ
                yield return new WaitForSeconds(_blinkInterval);

            }
            _spriteRenderer.enabled = true;
            //移動可
            pMove = true;
            //controller.enabled = true;
        }

    }

    //コルーチン
    private IEnumerator SE_damage()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_6();
        yield return new WaitForSeconds(0.3f);
    }

    //スピードアップSE
    private IEnumerator SE_Speed()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_7();
        yield return new WaitForSeconds(0.3f);
    }

    //クールタイム終了
    private IEnumerator SE_Cool_End()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_14();
        yield return new WaitForSeconds(0.3f);
    }

    //メニューを開く
    private IEnumerator SE_Menu()
    {
        Audio_SE_Script.instance.Audio_Bottan_SE_8();
        yield return new WaitForSeconds(0.3f);
    }

    //メニューを閉じる


    //死亡時
    private IEnumerator SE_Player_Dead()
    {
        Audio_Script.instance.Audio_Bottan_MAP_BGM_Stop();
        //時間停止
        //Time.timeScale = 0;
        Audio_SE_Script.instance.Audio_Bottan_SE_11();
        //ゲーム時間を停止
        Time.timeScale = 0;
       // Debug.Log("Time.timeScale" + Time.timeScale);
        //yield return new WaitForSeconds(3.0f);
        yield return new WaitForSecondsRealtime(4.2f);
        Destroy(gameObject);
        //ゲーム時間を戻す
        Time.timeScale = 1;
        Debug.Log("時間戻す" + Time.timeScale);
        //Debug.Log("Time.timeScale" + Time.timeScale);
        //ゲームオーバーシーンへ移動する
        SceneManager.LoadScene(Select_Scene);

        Debug.Log("ゲームオーバーシーン移動");
    }


}
