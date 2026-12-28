using UnityEngine;
using TMPro;

public class MainMenuScore : MonoBehaviour
{
    public TMP_Text highestScoreText;

    void Start()
    {
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);

        Debug.Log("MAIN MENU MEMBACA BEST SCORE: " + bestScore);

        highestScoreText.text = "HIGHEST SCORE: " + bestScore;
    }
}