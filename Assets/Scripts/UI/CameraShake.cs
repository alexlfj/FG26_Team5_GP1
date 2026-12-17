using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private float _duration = 0.2f;
    [SerializeField] private float _strength = 0.1f;
    public static CameraShake Instance { get; private set; }
    private Vector3 _startPosition;
    private Coroutine _currentShake;
     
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

    void Start()
    {
        _startPosition = transform.localPosition;
    }

    public void Shake()
    {
        if (_currentShake != null)
        {
            StopCoroutine(_currentShake);
        }

        _currentShake = StartCoroutine(ShakeRoutine(_duration, _strength));

    }

    private IEnumerator ShakeRoutine(float duration, float strength)
    {
        float timer = 0f;

        while (timer < duration)
        {
            transform.localPosition = _startPosition + Random.insideUnitSphere * strength;
            timer += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = _startPosition;
        _currentShake = null;
    }

}
