using TMPro;
using UnityEngine;

public class OutroResults : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;

    void Start()
    {
        scoreText.text = $"{Results.score}";
    }
}