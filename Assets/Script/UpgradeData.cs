
using UnityEngine;

[CreateAssetMenu(fileName = "New Upgrade", menuName = "Upgrade/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;

    public Sprite cardImage;
    public Sprite icon;

    [TextArea(2, 4)]
    public string description;

    public int maxLevel = 10;
}
