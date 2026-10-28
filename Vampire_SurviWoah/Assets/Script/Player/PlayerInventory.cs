using UnityEngine;
using System.Collections.Generic;

public class PlayerInventory : MonoBehaviour
{
    public Dictionary<UpgradeData, int> collectedUpgrades = new Dictionary<UpgradeData, int>();

    public void AddUpgrade(UpgradeData upgrade)
    {
        if (collectedUpgrades.ContainsKey(upgrade))
        {
            collectedUpgrades[upgrade]++;
        }
        else
        {
            collectedUpgrades.Add(upgrade, 1);
        }
    }

    public int GetUpgradeLevel(UpgradeData upgrade)
    {
        if (collectedUpgrades.ContainsKey(upgrade))
        {
            return collectedUpgrades[upgrade];
        }
        return 0;
    }
}
