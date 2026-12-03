using Unity.VisualScripting;
using UnityEngine;

//BGMのmaneger
public class Audio_Script : MonoBehaviour
{
    //BGM
    [SerializeField, Header("BGM")]
    public AudioClip Sound_BGM_0;//タイトル音楽
    public AudioClip Sound_BGM_1;//セレクト音楽
    public AudioClip Sound_BGM_2;//クリア音楽
    public AudioClip Sound_BGM_3;//ゲームオーバー音楽

    public AudioClip Sound_BGM_4;//タイトル音楽
    public AudioClip Sound_BGM_5;//タイトル音楽
    public AudioClip Sound_BGM_6;//タイトル音楽
    public AudioClip Sound_BGM_7;//タイトル音楽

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
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            audioSource.PlayOneShot(Sound_BGM_0);
        }
    }
}
