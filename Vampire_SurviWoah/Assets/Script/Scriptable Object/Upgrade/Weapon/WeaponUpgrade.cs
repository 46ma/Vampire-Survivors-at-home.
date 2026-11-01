using UnityEngine;

[System.Serializable]
public class WeaponLevelData
{
    [TextArea] public string levelDescription;
    public int addDamage;
    public float reduceCooldown;
    public int addProjectileCount;
    public float addArea;
}

[CreateAssetMenu(fileName = "NewWeaponUpgrade" , menuName = "Upgrades/Weapon Upgrade")]
public class WeaponUpgrade : UpgradeData
{
    [Header("Weapon Setting")]
    public GameObject weaponPrefab;
    [SerializeField] private WeaponData weaponData;

    [Header("Per-Level Upgrades (Start at Lv. 2)")]
    public WeaponLevelData[] levelBonuses;

    public override void ApplyUpgrade(GameObject player)
    {
        if (player == null) return;

        PlayerInventory inventory = player.GetComponent<PlayerInventory>();
        int currentLevel = inventory.GetUpgradeLevel(this);

        if (currentLevel == 1)
        {
            if (weaponPrefab != null)
            {
                Instantiate(weaponPrefab, player.transform.position, Quaternion.identity, player.transform);
            }
        }
        else
        {
            int bonusIndex = currentLevel - 2;

            if (bonusIndex < 0 || bonusIndex >= levelBonuses.Length) return;

            WeaponLevelData currentBonus = levelBonuses[bonusIndex];

            WeaponController[] allWeapons = player.GetComponentsInChildren<WeaponController>();
            foreach (WeaponController weapon in allWeapons)
            {
                if (weapon.weaponData == weaponData)
                {
                    if (bonusIndex >= 0 && bonusIndex < levelBonuses.Length)
                    {
                        weapon.bonusDamage += levelBonuses[bonusIndex].addDamage;
                        weapon.bonusCooldown += levelBonuses[bonusIndex].reduceCooldown;
                        weapon.bonusProjectileCount += levelBonuses[bonusIndex].addProjectileCount;
                    }
                    break;
                }
            }

            RangedWeaponController[] rangedWeapons = player.GetComponentsInChildren<RangedWeaponController>();
            foreach (RangedWeaponController rangedWeapon in rangedWeapons)
            {
                if (rangedWeapon.weaponData == weaponData)
                {
                    rangedWeapon.bonusDamage += currentBonus.addDamage;
                    rangedWeapon.bonusCooldown += currentBonus.reduceCooldown;
                    rangedWeapon.bonusProjectileCount += currentBonus.addProjectileCount;
                    return; 
                }
            }

            AuraWeaponController[] auraWeapons = player.GetComponentsInChildren<AuraWeaponController>();
            foreach (AuraWeaponController auraWeapon in auraWeapons)
            {
                if (auraWeapon.weaponData == weaponData)
                {
                    auraWeapon.bonusDamage += currentBonus.addDamage;
                    auraWeapon.bonusCooldown += currentBonus.reduceCooldown;
                    auraWeapon.bonusArea += currentBonus.addArea;
                    return;
                }
            }

            DropWeaponController[] dropWeapons = player.GetComponentsInChildren<DropWeaponController>();
            foreach (DropWeaponController dropWeapon in dropWeapons)
            {
                if (dropWeapon.weaponData == weaponData)
                {
                    dropWeapon.bonusDamage += currentBonus.addDamage;
                    dropWeapon.bonusCooldown += currentBonus.reduceCooldown;
                    dropWeapon.bonusProjectileCount += currentBonus.addProjectileCount;
                    dropWeapon.bonusArea += currentBonus.addArea;
                    return;
                }
            }
        }
    }
}
