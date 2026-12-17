using System.Collections;
using TMPro;
using UnityEngine;

public class ScorePopup : MonoBehaviour
{
    public static ScorePopup Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI _popupPrefab;
    [SerializeField] private Color _plusColor = Color.green;
    [SerializeField] private Color _minusColor = Color.red;
    [SerializeField] private float _lifeTime = 1f;
    [SerializeField] private float _floatSpeed = 100f;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }

        else if (Instance != this)
        {
            Destroy(this);
        }
    }

    public void Show(int amount)
    {
        TextMeshProUGUI popup = Instantiate(_popupPrefab, transform);
        
        if (amount > 0)
        {
            popup.text = "+" + amount;
            popup.color = _plusColor;
        }

        else
        {
            popup.text = amount.ToString();
            popup.color = _minusColor;
        }
        
        StartCoroutine(FloatAndFade(popup));
    }

    private IEnumerator FloatAndFade(TextMeshProUGUI popup)
    {
        float timer = 0f;

        while (timer < _lifeTime)
        {
            popup.transform.position += Vector3.up * _floatSpeed * Time.deltaTime;
            popup.alpha = 1 - timer / _lifeTime;
            timer += Time.deltaTime;
            yield return null;
        }
        
        Destroy(popup.gameObject);
    }
}