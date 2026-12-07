using UnityEngine;


//SEのmaneger
public class Audio_SE_Script : MonoBehaviour
{
    public static Audio_SE_Script instance;//インスタンス
    //SE
    [SerializeField, Header("SE")]
    public AudioClip Sound_SE_0;//決定の音
    public AudioClip Sound_SE_1;//キャンセルの音
    public AudioClip Sound_SE_2;//回復の音
    public AudioClip Sound_SE_3;// 3 2 1の音
    public AudioClip Sound_SE_4;// Goの音
    public AudioClip Sound_SE_5;// プレイヤーのダメージ音
    public AudioClip Sound_SE_6;// プレイヤーのスピードアップ音
    public AudioClip Sound_SE_7;// プレイヤーのメニュー開く
    public AudioClip Sound_SE_8;// プレイヤーのメニュー閉じる
    public AudioClip Sound_SE_9;// コイン入手の音
    public AudioClip Sound_SE_10;// 死亡時の音
    public AudioClip Sound_SE_11;// クリアの音
    public AudioClip Sound_SE_12;// ゴールSE
    public AudioClip Sound_SE_13;// クールタイムSE

    //Audio
    [SerializeField, Header("AudioSource")]
    AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Componentを取得
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //音声確認
        // 右
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
           // audioSource.PlayOneShot(Sound_SE_2);
        }
    }

    void Awake()
    {
        instance = this;
    }

    //はいの音
    public void Audio_Bottan_SE_1()
    {
        
        audioSource.PlayOneShot(Sound_SE_0);
      //  Debug.Log("SE:Audio_Bottan_SE_1"+ Sound_SE_0 +"を鳴らした");
    }

    //いいえの音
    public void Audio_Bottan_SE_2()
    {
        audioSource.PlayOneShot(Sound_SE_1);
      //  Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_1 + "を鳴らした");
    }

    //回復の音
    public void Audio_Bottan_SE_3()
    {
        audioSource.PlayOneShot(Sound_SE_2);
      //  Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_2 + "を鳴らした");
    }
    // 3 2 1の音
    public void Audio_Bottan_SE_4()
    {
        audioSource.PlayOneShot(Sound_SE_3);
      //  Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_3 + "を鳴らした");
    }
    // Goの音
    public void Audio_Bottan_SE_5()
    {
        audioSource.PlayOneShot(Sound_SE_4);
       // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_4 + "を鳴らした");
    }
    public void Audio_Bottan_SE_6()
    {
        audioSource.PlayOneShot(Sound_SE_5);
       // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_5 + "を鳴らした");
    }
    public void Audio_Bottan_SE_7()
    {
        audioSource.PlayOneShot(Sound_SE_6);
       // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_6 + "を鳴らした");
    }
    public void Audio_Bottan_SE_8()
    {
        audioSource.PlayOneShot(Sound_SE_7);
       // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_7 + "を鳴らした");
    }
    public void Audio_Bottan_SE_9()
    {
        audioSource.PlayOneShot(Sound_SE_8);
       // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_8 + "を鳴らした");
    }
    public void Audio_Bottan_SE_10()
    {
        audioSource.PlayOneShot(Sound_SE_9);
       // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_9 + "を鳴らした");
    }
    public void Audio_Bottan_SE_11()
    {
        audioSource.PlayOneShot(Sound_SE_10);
        // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_10 + "を鳴らした");
    }

    public void Audio_Bottan_SE_12()
    {
        audioSource.PlayOneShot(Sound_SE_11);
        // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_11 + "を鳴らした");
    }
    public void Audio_Bottan_SE_13()
    {
        audioSource.PlayOneShot(Sound_SE_12);
        // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_12 + "を鳴らした");
    }

    //クールタイム
    public void Audio_Bottan_SE_14()
    {
        audioSource.PlayOneShot(Sound_SE_13);
        // Debug.Log("SE:Audio_Bottan_SE_1" + Sound_SE_13 + "を鳴らした");
    }
}
