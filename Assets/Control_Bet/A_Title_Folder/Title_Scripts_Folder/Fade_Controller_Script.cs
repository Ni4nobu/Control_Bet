using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Fade_Controller_Script : MonoBehaviour
{
    public CanvasGroup canvasGroup;//取得
    public float fadeDuration = 15.0f;//フェードにかける時間
    public static Fade_Controller_Script instance;//インスタンス
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canvasGroup.alpha = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void FadeOut()
    {
        StartCoroutine(Fade(1, 0));
    }

    public void FadeIn()
    {
        StartCoroutine(Fade(0, 1));
    }
    IEnumerator Fade(float start, float end)
    {
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            canvasGroup.alpha = Mathf.Lerp(start, end, t);
            yield return null;
        }
        canvasGroup.alpha = end;
    }

    void Awake()
    {
        instance = this;
    }
}
