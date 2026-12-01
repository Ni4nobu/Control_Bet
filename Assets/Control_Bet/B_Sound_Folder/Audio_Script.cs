using Unity.VisualScripting;
using UnityEngine;

//BGMÇÃmaneger
public class Audio_Script : MonoBehaviour
{
    //BGM
    [SerializeField, Header("BGM")]
    public AudioClip Sound_BGM_0;
    //public AudioClip Sound_BGM_1;
    //public AudioClip Sound_BGM_2;
    //public AudioClip Sound_BGM_3;

    //Audio
    [SerializeField, Header("AudioSource")]
    AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ComponentÇéÊìæ
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        //âπê∫ämîF
        // ç∂
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            audioSource.PlayOneShot(Sound_BGM_0);
        }
    }
}
