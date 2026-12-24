using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [Header("Gameplay Score")]
    public TMP_Text ScoreText;
    public TMP_Text GameplayInt;

    private int score;
    private int bestScore;
    private int BestWave;
    private bool gameEnded;

    [Header("Game Over UI")]
    public GameObject GameOverPanel;
    public TMP_Text GameOverInt;
    public TMP_Text GameOverBestScore;

    [Header("You Win UI")]
    public GameObject YouWinPanel;
    public TMP_Text YouWinInt;
    public TMP_Text YouWinBestScore;

    [Header("Gameplay UI")]
    public GameObject gameplayUI;

    void Awake()
    {
        instance = this;

        GameOverPanel.SetActive(false);
        YouWinPanel.SetActive(false);

        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        BestWave = PlayerPrefs.GetInt("BestWave", 0);

        UpdateScore();
    }

    public void AddScore(int amount)
    {
        if (gameEnded) return;

        score += amount;
        UpdateScore();
    }

    void UpdateScore()
    {
        ScoreText.text = "Score:";
        GameplayInt.text = score.ToString();
    }

    public void UpdateBestWave(int wave)
    {
        if (gameEnded) return;

        if (wave > BestWave)
        {
            BestWave = wave;

            PlayerPrefs.SetInt("BestWave", BestWave);
            PlayerPrefs.Save();
        }
    }

    public void EndGame(bool win)
    {
        if (gameEnded) return;

        gameEnded = true;

        // Simpan Best Score
        if (score > bestScore)
        {
            bestScore = score;

            PlayerPrefs.SetInt("BestScore", bestScore);
            PlayerPrefs.Save();
        }

        // Tampilkan hasil score
        GameOverInt.text = score.ToString();
        YouWinInt.text = score.ToString();

        string resultText =
            "Best Score: " + bestScore +
            "\nBest Wave: " + BestWave;

        GameOverBestScore.text = resultText;
        YouWinBestScore.text = resultText;

        // Matikan seluruh UI gameplay
        gameplayUI.SetActive(false);

        // Tampilkan panel hasil
        if (win)
        {
            YouWinPanel.SetActive(true);
        }
        else
        {
            GameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}
