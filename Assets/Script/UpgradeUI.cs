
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
        public Image cardImage;
        public TMP_Text titleText;
        public TMP_Text descriptionText;
        public TMP_Text levelText;
    }

    [Header("Upgrade Cards")]
    public UpgradeCard[] cards;

    private List<UpgradeData> currentUpgrades;

    public void ShowUpgrades()
    {
        currentUpgrades = upgradeManager.GetRandomUpgrades();

        if (currentUpgrades.Count == 0)
        {
            Debug.Log("Tidak ada upgrade tersedia.");
            return;
        }

        upgradeManager.HideGameplayUI();

        upgradePanel.SetActive(true);
        Time.timeScale = 0f;

        for (int i = 0; i < cards.Length; i++)
        {
            if (i >= currentUpgrades.Count)
            {
                cards[i].button.gameObject.SetActive(false);
                continue;
            }

            UpgradeData upgrade = currentUpgrades[i];

            cards[i].button.gameObject.SetActive(true);

            if (cards[i].cardImage != null)
            {
                cards[i].cardImage.sprite = upgrade.cardImage;
                cards[i].cardImage.preserveAspect = true;
            }

            if (cards[i].titleText != null)
                cards[i].titleText.text = upgrade.upgradeName;

            if (cards[i].descriptionText != null)
                cards[i].descriptionText.text = upgrade.description;

            int currentLevel =
                upgradeManager.GetUpgradeLevel(upgrade);

            if (cards[i].levelText != null)
            {
                cards[i].levelText.text =
                    $"Lvl {currentLevel} → {currentLevel + 1}";
            }

            int index = i;

            cards[i].button.onClick.RemoveAllListeners();
            cards[i].button.onClick.AddListener(
                () => SelectUpgrade(index)
            );
        }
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

        Debug.Log("Upgrade dipilih: " + selected.upgradeName);
        Debug.Log(
            "Level: " + upgradeManager.GetUpgradeLevel(selected)
        );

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
}
