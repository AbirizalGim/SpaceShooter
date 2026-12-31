using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [Header("Upgrade Data")]
    public UpgradeData[] allUpgrade;

    [Header("Gameplay UI")]
    public GameObject gameplayScoreUI;
    public GameObject upgradePanel;

    private Dictionary<UpgradeData, int> upgradeLevels =
        new Dictionary<UpgradeData, int>();

    void Awake()
    {
        foreach (UpgradeData upgrade in allUpgrade)
        {
            if (upgrade != null && !upgradeLevels.ContainsKey(upgrade))
            {
                upgradeLevels.Add(upgrade, 0);
            }
        }
    }

    public int GetUpgradeLevel(UpgradeData upgrade)
    {
        if (upgrade == null || !upgradeLevels.ContainsKey(upgrade))
            return 0;

        return upgradeLevels[upgrade];
    }

    public void levelUp(UpgradeData upgrade)
    {
        if (upgrade == null || !upgradeLevels.ContainsKey(upgrade))
            return;

        if (upgradeLevels[upgrade] >= upgrade.maxLevel)
            return;

        upgradeLevels[upgrade]++;
    }

    public List<UpgradeData> GetRandomUpgrades()
    {
        List<UpgradeData> available = new List<UpgradeData>();

        foreach (UpgradeData upgrade in allUpgrade)
        {
            if (upgrade != null &&
                upgradeLevels.ContainsKey(upgrade) &&
                upgradeLevels[upgrade] < upgrade.maxLevel)
            {
                available.Add(upgrade);
            }
        }

        for (int i = 0; i < available.Count; i++)
        {
            int randomIndex = Random.Range(i, available.Count);

            UpgradeData temp = available[i];
            available[i] = available[randomIndex];
            available[randomIndex] = temp;
        }

        return available.GetRange(0, Mathf.Min(3, available.Count));
    }

    public void resetUpgrade()
    {
        foreach (UpgradeData upgrade in allUpgrade)
        {
            if (upgrade != null && upgradeLevels.ContainsKey(upgrade))
                upgradeLevels[upgrade] = 0;
        }

        Debug.Log("Semua upgrade berhasil di-reset ke level 0.");
    }

    public void HideGameplayUI()
    {
        if (gameplayScoreUI != null)
            gameplayScoreUI.SetActive(false);
    }

    public void ShowGameplayUI()
    {
        if (gameplayScoreUI != null)
            gameplayScoreUI.SetActive(true);
    }

    public void OpenUpgradePanel()
    {
        HideGameplayUI();

        if (upgradePanel != null)
            upgradePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void CloseUpgradePanel()
    {
        if (upgradePanel != null)
            upgradePanel.SetActive(false);

        ShowGameplayUI();

        Time.timeScale = 1f;
    }
}