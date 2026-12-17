using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Highscore : MonoBehaviour
{

    private List<int> _scores;

    private int _currentScore;

    void OnEnable()
    {
        _currentScore = Results.score;

        _scores = PersistentSettings.HighScores;

        _scores.Add(_currentScore);
        _scores.Sort();
        _scores.Reverse();

        while (_scores.Count > 5)
        {
            _scores.RemoveAt(5);
        }
        
        PersistentSettings.HighScores = _scores;

        for (int i = 0; i < _scores.Count; i++)
        {
            string scoreText = _scores[i].ToString();
            
            TMP_Text scoreLabel = transform.Find($"Score{i}").GetComponent<TMP_Text>();
            
            scoreLabel.text = $"{i + 1}. " + scoreText;
        }
        
        
    }
    
    

}
