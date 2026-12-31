using UnityEngine;
using TMPro;

public class MainMenuScore : MonoBehaviour
{
    public TMP_Text highestScoreText;

    void Start()
    {
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);

        highestScoreText.text = "HIGHEST SCORE: " + bestScore;
    }
}