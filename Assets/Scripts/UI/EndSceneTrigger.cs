using UnityEngine;
using UnityEngine.SceneManagement;

public class EndSceneTrigger : MonoBehaviour
{
    
    [SerializeField] private string sceneToLoad;
    [SerializeField] private bool playCelebration;

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            Results.score = GameManager.instance.totalScore;
            SoundManager.instance.StopRunning();
            
            if (playCelebration)
            {
                SoundManager.instance.Play(SoundType.FireWorks);
                SoundManager.instance.Play(SoundType.Cheering);
            }
            
            ScreenFader.instance.FadeToScene(sceneToLoad);
        }
    }
       
}
