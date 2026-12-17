using UnityEngine;

public class EndSceneScript : MonoBehaviour

{
    public void PlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("StartScene");

        if (SoundManager.instance != null)
        {
            Destroy(SoundManager.instance.gameObject);
        }
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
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
