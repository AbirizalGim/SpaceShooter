using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    public UpgradeManager upgradeManager;
    public GameObject upgradePanel;

    [System.Serializable]
    public class UpgradeCard
    {
        public Button button;
        public Image cardImage;
        public TMP_Text levelText;
    }

    public UpgradeCard[] cards;

    private List<UpgradeData> currentUpgrades;

    public void ShowUpgrades()
    {
        currentUpgrades = upgradeManager.GetRandomUpgrades();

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
            cards[i].cardImage.sprite = upgrade.cardImage;

            int currentLevel = upgradeManager.GetUpgradeLevel(upgrade);

            cards[i].levelText.text =
                $"Level {currentLevel} → {currentLevel + 1}";

            int index = i;

            cards[i].button.onClick.RemoveAllListeners();
            cards[i].button.onClick.AddListener(
                () => SelectUpgrade(index)
            );
        }
    }

    public void SelectUpgrade(int index)
    {
        if (index < 0 || index >= currentUpgrades.Count)
            return;

        UpgradeData selected = currentUpgrades[index];

        upgradeManager.levelUp(selected);

        PlayerShoot shooter = FindAnyObjectByType<PlayerShoot>();

        if (shooter != null)
            shooter.UpdateDamage();

        upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}