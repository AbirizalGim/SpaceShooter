
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeData", menuName = "Game/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public Sprite icon;

    [TextArea(2, 4)]
    public string description;

    public int maxLevel = 10;
}
