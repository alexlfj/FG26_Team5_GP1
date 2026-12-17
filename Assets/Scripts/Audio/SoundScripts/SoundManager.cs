using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    [SerializeField] private AudioMixer _mixer;
    [SerializeField] private AudioSource _effectsSource;
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private Sound[] _sounds;
    [SerializeField] private float _stepInterval = 0.3f;
    public static SoundManager instance { get; private set; }
    private bool _isRunning;
    private bool _isPaused = false;
    private float _countDown;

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

    void Update()
    {
        _isPaused = PauseMenu.instance.IsPaused;

        if (!_isRunning)
        {
            return;
        }

        _countDown -= Time.deltaTime;

        if (_countDown <= 0)
        {
            Play(SoundType.Footsteps);
            _countDown = _stepInterval; 
        }
    }

    public void Play(SoundType type)
    {
        if (_isPaused)
        {
            return;
        }

        foreach (Sound sound in _sounds)
        {
            if(sound.soundType == type)
            {
                int index = Random.Range(0, sound.clips.Length);
                _effectsSource.PlayOneShot(sound.clips[index], sound.volume);
                return;
            }

        }
        
    }

    public void PlayMusic(AudioClip clip)
    {
        _musicSource.clip = clip;
        _musicSource.Play();
    }

    public void StartRunning()
    {
        _isRunning = true;
        _countDown = 0;   
    }

    public void StopRunning()
    {
        _isRunning = false;
    }

    public void SetMusicVolume(float value)
    {
        _mixer.SetFloat("MusicVolume", Mathf.Log10(value) * 20);
    }

    public void SetSFXVolume(float value)
    {
        _mixer.SetFloat("SFXVolume", Mathf.Log10(value) * 20);
    }

    public void SetMasterVolume(float value)
    {
        _mixer.SetFloat("MasterVolume", Mathf.Log10(value) * 20);
    }
   
}
