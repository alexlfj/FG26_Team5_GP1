using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameDifficulty
{
    Normal,
    Hard,
    Hardest
}

public static class Results
{
    public static int score;
}

public class GameManager : MonoBehaviour
{
    
    public GameDifficulty difficulty => MainMenu.difficulty;
    
    private int _score;
    public int totalScore => _score;

    [SerializeField] private bool InheritsFromPreviousStage;
    
    public static GameManager instance { get; private set; }
    

    [SerializeField] private TMP_Text scoreText;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (InheritsFromPreviousStage)
        {
            _score = Results.score;
        }
    }

    public void AddScore(int amount)
    {
        _score += amount;
        //Debug.Log($"score: {_score}");
        scoreText.text = $"{_score}";
        ScorePopup.Instance.Show(amount);
    }

    public void RemoveScore(int amount)
    {
        _score -= amount;
        //Debug.Log($"score: {_score}");
        scoreText.text = $"{_score}";
        ScorePopup.Instance.Show(-amount);
    }
}