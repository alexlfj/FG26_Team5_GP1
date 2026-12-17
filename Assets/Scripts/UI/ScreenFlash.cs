using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ScreenFlash : MonoBehaviour
{
    public static ScreenFlash Instance { get; private set; }
    [Header("Flash Settings")]
    [SerializeField] private Image screenFlashOverlay;
    [SerializeField] private Color flashColor = new Color(1f, 0f, 0f, 0.5f);
    [SerializeField] private float flashDuration = 0.2f;

    private Coroutine flashRoutine;

    private void Awake()
    {
        Instance = this;
    }

    public void Flash()
    {
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(FlashCoroutine()); ;
    }

    private IEnumerator FlashCoroutine()
    {
        float t = 0f;
        while (t < flashDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(flashColor.a, 0f, t / flashDuration);
            screenFlashOverlay.color = new Color(flashColor.r, flashColor.g, flashColor.b, alpha);
            yield return null;
        }
        screenFlashOverlay.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0f);
        flashRoutine = null;
    }
}
