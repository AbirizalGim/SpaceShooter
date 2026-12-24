
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSetting : MonoBehaviour
{
    public void RestartGameGame()
    {
        Debug.Log("Restart Game: Memuat ulang scene...");
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );

        Debug.Log("Restart berhasil dipanggil. Upgrade akan reset.");
    }

    public void BackMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }

    public void MainGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main");
    }
}
