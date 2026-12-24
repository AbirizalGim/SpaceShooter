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

            // Atur tulisan level
            if (cards[i].levelText != null)
            {
                cards[i].levelText.gameObject.SetActive(true);

                cards[i].levelText.text =
                    $"Lvl {currentLevel} → {currentLevel + 1}";

                Debug.Log(
                    $"Card {i} | Level {currentLevel} → {currentLevel + 1}"
                );
            }
            else
            {
                Debug.LogError($"Level Text pada Card {i} belum diisi!");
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
        {
            return;
        }

        UpgradeData selected = currentUpgrades[index];

        upgradeManager.levelUp(selected);

        Debug.Log("Upgrade dipilih: " + selected.upgradeName);
        Debug.Log("Level: " + upgradeManager.GetUpgradeLevel(selected));

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();

        if (player != null)
        {
            player.UpdateMoveSpeed();
            player.UpdateInvincibility();
        }

        PlayerShoot shooter = FindAnyObjectByType<PlayerShoot>();

        if (shooter != null)
        {
            shooter.UpdateDamage();
            shooter.UpdateFireRate();
        }

        upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
