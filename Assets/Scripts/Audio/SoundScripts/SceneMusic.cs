using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    [SerializeField] private AudioClip _trackTwo;
    void Start()
    {
        SoundManager.instance.PlayMusic(_trackTwo);
    }

}
