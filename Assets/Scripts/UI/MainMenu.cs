using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public static GameDifficulty difficulty;
    public void PlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }

    public void SetNormal()
    {
        difficulty = GameDifficulty.Normal;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }

    public void SetHard()
    {
        difficulty = GameDifficulty.Hard;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }
    
    public void SetHardest()
    {
        difficulty = GameDifficulty.Hardest;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }
}
