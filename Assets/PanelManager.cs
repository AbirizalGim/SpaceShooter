
using UnityEngine;

public class PanelManager : MonoBehaviour
{
    private PlayerControls controls;

    [Header("Pause Menu")]
    public GameObject pausePanel;

    [Header("Upgrade UI")]
    public GameObject upgradePanel;

    void Awake()
    {
        controls = new PlayerControls();
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }

    void OnDestroy()
    {
        controls.Dispose();
    }

    void Update()
    {
        if (controls.Player.Pause.WasPressedThisFrame())
        {
            // Blokir pause saat upgrade muncul
            if (upgradePanel != null &&
                upgradePanel.activeInHierarchy)
            {
                return;
            }

            if (pausePanel.activeSelf)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
