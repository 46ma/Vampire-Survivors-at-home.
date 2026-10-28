using UnityEngine;

public abstract class UpgradeData : ScriptableObject
{
    [Header("Upgrade Info")]
    public string upgradeName;
    [TextArea(2, 3)] public string description;
    public Sprite icon;
    public int maxLevel = 1;

    public abstract void ApplyUpgrade(GameObject player);
}
