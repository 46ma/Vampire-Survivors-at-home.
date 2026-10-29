using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

[System.Serializable]
public class UpgradeSlotUI
{
    public GameObject slotRoot;
    public Image itemIcon;
    public Image[] levelIndicators;
}

public class PlayerInventory : MonoBehaviour
{
    public Dictionary<UpgradeData, int> collectedUpgrades = new Dictionary<UpgradeData, int>();

    [Header("Inventory Slots")]
    [SerializeField] private int maxUpgradeWeaponSlots = 5;
    [SerializeField] private int maxUpgradeStatSlots = 5;
    private int currentWeaponCount = 0;
    private int currentStatCount = 0;

    [Header("UI Slots")]
    public UpgradeSlotUI[] weaponIcons;
    public UpgradeSlotUI[] statIcons;
    private Dictionary<UpgradeData, UpgradeSlotUI> upgradeToUI = new Dictionary<UpgradeData, UpgradeSlotUI>();

    [Header("Starting Equipment")]
    public WeaponUpgrade startingWeaponData;

    private void Start()
    {
        foreach (UpgradeSlotUI slot in weaponIcons) slot.slotRoot.SetActive(false);
        foreach (UpgradeSlotUI slot in statIcons) slot.slotRoot.SetActive(false);

        if (startingWeaponData != null)
        {

            RegisterStartingWeapon(startingWeaponData);
        }
    }

    private void RegisterStartingWeapon(UpgradeData upgrade)
    {
        collectedUpgrades.Add(upgrade, 1);
        UpgradeSlotUI targetSlot = null;

        if (upgrade is WeaponUpgrade && currentWeaponCount < weaponIcons.Length)
        {
            targetSlot = weaponIcons[currentWeaponCount];
            currentWeaponCount++;
        }

        if (targetSlot != null)
        {
            targetSlot.slotRoot.SetActive(true);
            targetSlot.itemIcon.sprite = upgrade.icon;
            upgradeToUI.Add(upgrade, targetSlot);
            UpdateLevelColors(targetSlot, 1);
        }
    }



    public void AddUpgrade(UpgradeData upgrade)
    {
        if (collectedUpgrades.ContainsKey(upgrade))
        {
            collectedUpgrades[upgrade]++;

            int currentLevel = collectedUpgrades[upgrade];
            if (upgradeToUI.ContainsKey(upgrade))
            {
                UpdateLevelColors(upgradeToUI[upgrade], currentLevel);
            }
        }
        else
        {
            collectedUpgrades.Add(upgrade, 1);
            UpgradeSlotUI targetSlot = null;

            if (upgrade is WeaponUpgrade && currentWeaponCount < weaponIcons.Length)
            {
                targetSlot = weaponIcons[currentWeaponCount];
                currentWeaponCount++;
            }
            else if (upgrade is StatUpgrade && currentStatCount < statIcons.Length)
            {
                targetSlot = statIcons[currentStatCount];
                currentStatCount++;
            }

            if (targetSlot != null)
            {
                targetSlot.slotRoot.SetActive(true);
                targetSlot.itemIcon.sprite = upgrade.icon;
                upgradeToUI.Add(upgrade, targetSlot);

                UpdateLevelColors(targetSlot, 1);
            }
        }
    }

    private void UpdateLevelColors(UpgradeSlotUI slot, int level)
    {
        for (int i = 0; i < slot.levelIndicators.Length; i++)
        {
            if (i < level)
            {
                slot.levelIndicators[i].color = Color.white;
            }
            else
            {
                slot.levelIndicators[i].color = Color.black;
            }
        }
    }

    public int GetUpgradeLevel(UpgradeData upgrade)
    {
        if (collectedUpgrades.ContainsKey(upgrade)) return collectedUpgrades[upgrade];

        return 0;
    }

    public bool CanAddNewUpgrade(UpgradeData upgrade)
    {
        if (collectedUpgrades.ContainsKey(upgrade)) return true;

        if (upgrade is WeaponUpgrade)
        {
            return currentWeaponCount < maxUpgradeWeaponSlots;
        }

        if (upgrade is StatUpgrade)
        {
            return currentStatCount < maxUpgradeStatSlots;
        }

        return true;
    }
}
