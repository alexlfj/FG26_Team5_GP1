using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu instance { get; private set; }
    [SerializeField] private GameObject _panel;
    [SerializeField] private GameObject _firstSelected;
    private bool _isPaused;
    public bool IsPaused => _isPaused;

    private float _savedTimeScale;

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
        _panel.SetActive(false);
    }

    void Update()
    {
        bool keyboardPause = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool gamepadPause  = Gamepad.current  != null && Gamepad.current.startButton.wasPressedThisFrame;

        if (keyboardPause || gamepadPause)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        _isPaused = !_isPaused;
        _panel.SetActive(_isPaused);
        

        if (_isPaused)
        {
            _savedTimeScale = Time.timeScale;
            EventSystem.current.SetSelectedGameObject(_firstSelected);
            Time.timeScale = 0;
            
        }

        else
        {
            Time.timeScale = _savedTimeScale;
            
        }
    }

    public void OnMasterChanged(float value)
    {
        SoundManager.instance.SetMasterVolume(value);
    }

    public void OnMusicChanged(float value)
    {
        SoundManager.instance.SetMusicVolume(value);
    }

    public void OnSFXChanged(float value)
    {
        SoundManager.instance.SetSFXVolume(value);
    }

    public void OnContrastChanged(float value)
    {
        ContrastController.instance.SetContrast(value);
    }
    
    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
        TogglePause();
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}