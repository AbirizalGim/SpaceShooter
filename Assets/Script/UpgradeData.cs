
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeData", menuName = "Game/Upgrade Data")]
public class UpgradeData : ScriptableObject
{
    public string upgradeName;
    public Sprite cardImage;

    [TextArea(2, 4)]

    public int maxLevel = 10;
}
