using System.Collections.Generic;
using UnityEngine;

public class PersistentSettings 
{
    const int DefaultHighScore = 0;
    
    public static List<int> HighScores
    {
        get 
        { 
            List<int> highScores = new List<int>();
            
            for (int i = 0; i <= 4; i++)
            {
                highScores.Add(PlayerPrefs.GetInt($"HighScore{i}", DefaultHighScore));
            }
            
            return highScores;
        }

        set 
        {
            for (int i = 0; i < value.Count; i++)
            {
                PlayerPrefs.SetInt($"HighScore{i}", value[i]);
            }
            
            PlayerPrefs.Save();
        }
    }
}