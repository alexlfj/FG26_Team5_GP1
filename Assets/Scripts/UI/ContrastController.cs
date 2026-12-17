using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ContrastController : MonoBehaviour
{

    public static ContrastController instance { get; private set; }
    [SerializeField] private Volume _volume;
    private ColorAdjustments _colorAdjustments;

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

    void Start()
    {
        _volume.profile.TryGet(out _colorAdjustments);
    }

    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            SetContrast(50f);
        }

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            SetContrast(-50f);
        }
    }

    public void SetContrast(float value)
    {
        _colorAdjustments.contrast.Override(value);
    }
}