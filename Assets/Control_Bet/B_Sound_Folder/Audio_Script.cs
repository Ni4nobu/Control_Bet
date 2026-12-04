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
    //public AudioClip Sound_BGM_4;//音楽
    //public AudioClip Sound_BGM_5;//音楽
    //public AudioClip Sound_BGM_6;//音楽
    //public AudioClip Sound_BGM_7;//音楽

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
        // 左
        if (Input.GetKeyDown(KeyCode.LeftArrow) && BGM_ON_OFF == true)
        {
            BGM_Stop();
            //audioSource.Play(Sound_BGM_0);
            BGM_ON_OFF = false;
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow)&&BGM_ON_OFF == false)
        {
            BGM_Stop();
            //audioSource.Play(Sound_BGM_0);
            BGM_ON_OFF = true;
        }
        
    }
    //インスタンス
    void Awake()
    {
        instance = this;
    }

    //シーンBGM
    public void Audio_Bottan_BGM_0()
    {

        audioSource.PlayOneShot(Sound_BGM_0);
        Debug.Log("SE:Audio_BGM_0"+ Sound_BGM_0 +"を鳴らした");
    }
    public void Audio_Bottan_BGM_1()
    {

        audioSource.PlayOneShot(Sound_BGM_1);
        Debug.Log("SE:Audio_BGM_0" + Sound_BGM_1 + "を鳴らした");
    }
    public void Audio_Bottan_BGM_2()
    {

        audioSource.PlayOneShot(Sound_BGM_2);
        Debug.Log("SE:Audio_BGM_0" + Sound_BGM_2 + "を鳴らした");
    }
    public void Audio_Bottan_BGM_3()
    {

        audioSource.PlayOneShot(Sound_BGM_3);
        Debug.Log("SE:Audio_BGM_0" + Sound_BGM_3 + "を鳴らした");
    }
    public void BGM_Stop()
    {
        audioSource.Stop();
        Debug.Log("BGM停止");
    }

    //-------------------------MAP_BGM--------------------------------
}
