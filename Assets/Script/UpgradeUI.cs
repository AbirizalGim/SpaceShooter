
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    [Header("Upgrade Manager")]
    public UpgradeManager upgradeManager;

    [Header("Upgrade Panel")]
    public GameObject upgradePanel;

    [System.Serializable]
    public class UpgradeCard
    {
        public Button button;
        public Image backgroundImage;
        public Image iconImage;
        public TMP_Text titleText;
        public TMP_Text descriptionText;
        public TMP_Text levelText;
    }

    [Header("Upgrade Cards")]
    public UpgradeCard[] cards;

    [Header("Max Upgrade UI")]
    public TMP_Text maxUpgradeText;
    public Button closeButton;

    private List<UpgradeData> currentUpgrades;
    private bool allUpgradeMaxed = false;

    void Start()
    {
    }

    public void ShowUpgrades()
    {
        // Jangan tampilkan panel lagi setelah semua upgrade maksimal.
        if (allUpgradeMaxed)
            return;

        currentUpgrades = upgradeManager.GetRandomUpgrades();

        // Semua upgrade sudah maksimal.
        if (currentUpgrades.Count == 0)
        {
            ShowMaxUpgradePanel();
            return;
        }

        upgradeManager.HideGameplayUI();

        upgradePanel.SetActive(true);
        Time.timeScale = 0f;

        if (maxUpgradeText != null)
            maxUpgradeText.gameObject.SetActive(false);

        if (closeButton != null)
            closeButton.gameObject.SetActive(false);

        for (int i = 0; i < cards.Length; i++)
        {
            UpgradeCard card = cards[i];

            if (i >= currentUpgrades.Count)
            {
                card.button.gameObject.SetActive(false);
                continue;
            }

            UpgradeData upgrade = currentUpgrades[i];

            card.button.gameObject.SetActive(true);

            // ICON
            if (card.iconImage != null)
            {
                card.iconImage.sprite = upgrade.icon;
                card.iconImage.enabled = upgrade.icon != null;
                card.iconImage.preserveAspect = true;
            }

            // TITLE
            if (card.titleText != null)
                card.titleText.text = upgrade.upgradeName;

            // DESCRIPTION
            if (card.descriptionText != null)
                card.descriptionText.text = upgrade.description;

            // LEVEL
            int currentLevel =
                upgradeManager.GetUpgradeLevel(upgrade);

            if (card.levelText != null)
            {
                card.levelText.text =
                    $"Lvl {currentLevel} → {currentLevel + 1}";
            }

            int index = i;

            card.button.onClick.RemoveAllListeners();
            card.button.onClick.AddListener(
                () => SelectUpgrade(index)
            );
        }
    }

    void ShowMaxUpgradePanel()
    {
        allUpgradeMaxed = true;

        // Sembunyikan semua kartu.
        foreach (UpgradeCard card in cards)
        {
            card.button.gameObject.SetActive(false);
        }

        // Tampilkan pesan.
        if (maxUpgradeText != null)
        {

            maxUpgradeText.gameObject.SetActive(true);
        }

        // Tampilkan tombol Close.
        if (closeButton != null)
        {
            closeButton.gameObject.SetActive(true);

            closeButton.onClick.RemoveAllListeners();
            closeButton.onClick.AddListener(
                CloseMaxUpgradePanel
            );
        }

        upgradeManager.HideGameplayUI();

        upgradePanel.SetActive(true);
        Time.timeScale = 0f;

    }

    public void SelectUpgrade(int index)
    {
        if (currentUpgrades == null ||
            index < 0 ||
            index >= currentUpgrades.Count)
            return;

        if (AudioManager.instance != null)
            AudioManager.instance.PlayUpgradeSelected();

        UpgradeData selected = currentUpgrades[index];

        upgradeManager.levelUp(selected);

        PlayerMovement player =
            FindAnyObjectByType<PlayerMovement>();

        if (player != null)
        {
            player.UpdateMoveSpeed();
            player.UpdateInvincibility();
        }

        PlayerShoot shooter =
            FindAnyObjectByType<PlayerShoot>();

        if (shooter != null)
        {
            shooter.UpdateDamage();
            shooter.UpdateFireRate();
        }

        upgradePanel.SetActive(false);

        upgradeManager.ShowGameplayUI();

        Time.timeScale = 1f;
    }

    public void CloseMaxUpgradePanel()
    {
        upgradePanel.SetActive(false);

        upgradeManager.ShowGameplayUI();

        Time.timeScale = 1f;

    }
}
