using UnityEngine;

[System.Serializable]
public class WeaponLevelData
{
    [TextArea] public string levelDescription;
    public int addDamage;
    public float reduceCooldown;
    public int addProjectileCount;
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
            WeaponController[] allWeapons = player.GetComponentsInChildren<WeaponController>();
            foreach (WeaponController weapon in allWeapons)
            {
                if (weapon.weaponData == weaponData)
                {
                    int bonusIndex = currentLevel - 2;
                    if (bonusIndex >= 0 && bonusIndex < levelBonuses.Length)
                    {
                        weapon.bonusDamage += levelBonuses[bonusIndex].addDamage;
                        weapon.bonusCooldown += levelBonuses[bonusIndex].reduceCooldown;
                        weapon.bonusProjectileCount += levelBonuses[bonusIndex].addProjectileCount;
                    }
                    break;
                }
            }
        }
    }
}
