using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FlashImage : MonoBehaviour
{
    
    [SerializeField] private Texture2D controllerImage;

    private RawImage _rawImage;
    private Texture _tutorialImage;
    
    [SerializeField] private float flashDuration = 0.5f;

    void Start()
    {
        _rawImage = GetComponent<RawImage>();
        _tutorialImage = _rawImage.texture;
        
        StartCoroutine(FlashImageCoroutine(flashDuration));
    }


    private IEnumerator FlashImageCoroutine(float duration)
    {
        
        while (this.gameObject.activeSelf)
        {
            _rawImage.texture = controllerImage;
        
            yield return new WaitForSecondsRealtime(duration);
        
            _rawImage.texture = _tutorialImage;
            
            yield return new WaitForSecondsRealtime(duration);
        }
    }
}
