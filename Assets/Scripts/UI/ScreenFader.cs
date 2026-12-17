using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;  
using System.Collections;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader instance { get; private set; }

    public Image fadeImage;
    public float fadeDuration = 2f;
    public float holdDuration = 1.5f;

    private bool _isFading; 

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }
    
    public void FadeToScene(string sceneName)
    {
        if (_isFading)
        {
            return;
        }

        _isFading = true;
        StartCoroutine(FadeToSceneRoutine(sceneName));
    }
    
    private IEnumerator FadeToSceneRoutine(string sceneName)
    {
        yield return Fade(fadeDuration, true);                    
        yield return SceneManager.LoadSceneAsync(sceneName);      
        yield return new WaitForSecondsRealtime(holdDuration);    
        yield return Fade(fadeDuration, false);                   

        _isFading = false;                                        
    }

    private IEnumerator Fade(float duration, bool toBlack)
    {
        float startAlpha;
        float endAlpha;

        if (toBlack)
        {
            startAlpha = 0f;
            endAlpha = 1f;
        }
        else
        {
            startAlpha = 1f;
            endAlpha = 0f;
        }

        Color imgColor = fadeImage.color;
        imgColor.a = startAlpha;
        fadeImage.color = imgColor;

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            imgColor.a = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            fadeImage.color = imgColor;
            yield return null;
        }
    }
}