using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class OpeningSequence : MonoBehaviour
{
    public Image fadeImage;
    public float fadeInDuration = 2f;
    public float waitVisibleDuration = 1.5f;
    public float fadeOutDuration = 2f;
    public string nextSceneName;

    void Start()
    {
        SoundManager.instance.Play(SoundType.Intro);
        if (fadeImage != null)
        {
            StartCoroutine(FadeAndLoad());
        }
        else
        {
            Debug.LogError("Fade Image is not assigned!");
        }
    }

    private IEnumerator FadeAndLoad()
    {
        Color imgColor = fadeImage.color;
        imgColor.a = 0f;
        fadeImage.color = imgColor;

        float timer = 0f;
        while (timer < fadeInDuration)
        {
            timer += Time.deltaTime;
            imgColor.a = Mathf.Lerp(0f, 1f, timer / fadeInDuration);
            fadeImage.color = imgColor;
            yield return null;
        }

        yield return new WaitForSeconds(waitVisibleDuration);

        timer = 0f;
        while (timer < fadeOutDuration)
        {
            timer += Time.deltaTime;
            imgColor.a = Mathf.Lerp(1f, 0f, timer / fadeOutDuration);
            fadeImage.color = imgColor;
            yield return null;
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            Debug.LogWarning("No Next Scene Name provided!");
        }
    }
}