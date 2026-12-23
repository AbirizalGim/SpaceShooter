using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public UpgradeData[] allUpgrade;
    private Dictionary<UpgradeData, int> upgradeLevels= new Dictionary<UpgradeData, int>();
    void Awake()
    {
        foreach(UpgradeData upgrade in allUpgrade)
        {
            upgradeLevels.Add(upgrade,0);
        }
    }
    public int GetUpgradeLevel(UpgradeData upgrade)
    {
        return upgradeLevels[upgrade];
    }
    public void levelUp(UpgradeData upgrade)
    {
        if(upgradeLevels[upgrade]>=upgrade.maxLevel)
        return;

        upgradeLevels[upgrade]++;
    }
    public List<UpgradeData> GetRandomUpgrades()
    {
        List<UpgradeData> available = new List<UpgradeData>();
        foreach(UpgradeData upgrade in allUpgrade)
        {
            if(upgradeLevels[upgrade]<upgrade.maxLevel)
            available.Add(upgrade);
        }
        for(int i = 0; i < available.Count; i++)
        {
            int randomIndex=Random.Range(i, available.Count);

            UpgradeData temp=available[i];
            available[i]=available[randomIndex];
            available[randomIndex]=temp;
        }
        return available.GetRange(0, Mathf.Min(3, available.Count));
    }
    public void resetUpgrade()
    {
        foreach(UpgradeData upgrade in allUpgrade)
        {
            upgradeLevels[upgrade]=0;
        }
    }
}
