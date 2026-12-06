using Unity.VisualScripting;
using UnityEngine;

//BGMのmaneger
public class Audio_Script : MonoBehaviour
{
    public static Audio_Script instance;//インスタンス

    public bool BGM_ON_OFF = false;//BGMを再生や止めたりする 
   
    //BGM
    [SerializeField, Header("BGM")]
    public AudioClip Sound_BGM_0;//タイトル音楽
    public AudioClip Sound_BGM_1;//セレクト音楽
    public AudioClip Sound_BGM_2;//クリア音楽
    public AudioClip Sound_BGM_3;//ゲームオーバー音楽

    //MAP内
    public AudioClip Sound_BGM_4;//目標：移動音楽
    public AudioClip Sound_BGM_5;//目標：時間音楽
    public AudioClip Sound_BGM_6;//目標：コイン音楽
    public AudioClip Sound_BGM_7;//目標：ゴール音楽

    //Audio
    [SerializeField, Header("AudioSource")]
    AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Componentを取得
        audioSource = GetComponent<AudioSource>();
        //audioSource.clip = Sound_BGM_0;//使用する曲
    }

    // Update is called once per frame
    void Update()
    {
        //音声確認
        // F8音声確認
        if (Input.GetKeyDown(KeyCode.F8) && BGM_ON_OFF == false)
        {
            Debug.Log("F8テスト再生");
            BGM_Stop();
            audioSource.Play();
            BGM_ON_OFF = true;
            return;
        }
        if (Input.GetKeyDown(KeyCode.F8) && BGM_ON_OFF == true)
        {
            Debug.Log("F8テスト停止");
            BGM_Stop();
            BGM_ON_OFF = false;
            return;
        }
        //F6音声停止
        if (Input.GetKeyDown(KeyCode.F6))
        {
            Debug.Log("F6音声停止");
            BGM_Stop();
            BGM_ON_OFF = false;
            return;
        }
    }
    //BGM切り替え
    //public void ChangingBGM(AudioClip new_bgm_clip)//新しい曲に変える
    //{
    //    BGM_Stop();
    //    audioSource.clip = new_bgm_clip;
    //}

    //曲を再生する
    public void BGM_Start()
    {
        audioSource.Play();
        Debug.Log("BGM再生");
        BGM_ON_OFF = true;
    }

    //曲を止める
    public void BGM_Stop()
    {
        audioSource.Stop();
        Debug.Log("BGM停止");
        BGM_ON_OFF = false;
    }

    //インスタンス
    void Awake()
    {
        instance = this;
    }

    //-------------------------シーンBGM-----------------------------

    //タイトル音楽
    public void Audio_Bottan_BGM_0()
    {
        BGM_Stop();
        audioSource.clip = Sound_BGM_0;
        BGM_Start();
        Debug.Log("SE:Audio_BGM_0"+ Sound_BGM_0 +"を鳴らした");
    }

    //セレクト音楽
    public void Audio_Bottan_BGM_1()
    {
        BGM_Stop();
        audioSource.clip = Sound_BGM_1;
        BGM_Start();
        Debug.Log("SE:Audio_BGM_0" + Sound_BGM_1 + "を鳴らした");
    }

    //クリア音楽
    public void Audio_Bottan_BGM_2()
    {
        BGM_Stop();
        audioSource.clip = Sound_BGM_2;
        BGM_Start();
        Debug.Log("SE:Audio_BGM_0" + Sound_BGM_2 + "を鳴らした");
    }

    //ゲームオーバー音楽
    public void Audio_Bottan_BGM_3()
    {
        BGM_Stop();
        audioSource.clip = Sound_BGM_3;
        BGM_Start();
        Debug.Log("SE:Audio_BGM_0" + Sound_BGM_3 + "を鳴らした");
    }





    //-------------------------MAP_BGM--------------------------------

    public void Audio_Bottan_MAP_BGM_Stop()
    {
        BGM_Stop();
        Debug.Log("曲の停止");
    }

    //目標：移動音楽
    public void Audio_Bottan_BGM_4()
    {
        BGM_Stop();
        audioSource.clip = Sound_BGM_4;
        Debug.Log("曲の入れ替え："+ audioSource.clip);
        BGM_Start();
    }

    //目標：時間音楽
    public void Audio_Bottan_BGM_5()
    {
        BGM_Stop();
        audioSource.clip = Sound_BGM_5;
        Debug.Log("曲の入れ替え：" + audioSource.clip);
        BGM_Start();
    }

    //目標：コイン音楽
    public void Audio_Bottan_BGM_6()
    {
        BGM_Stop();
        audioSource.clip = Sound_BGM_6;
        Debug.Log("曲の入れ替え：" + audioSource.clip);
        BGM_Start();
    }

    //目標：ゴール音楽
    public void Audio_Bottan_BGM_7()
    {
        BGM_Stop();
        audioSource.clip = Sound_BGM_7;
        Debug.Log("曲の入れ替え：" + audioSource.clip);
        BGM_Start();
    }
}
