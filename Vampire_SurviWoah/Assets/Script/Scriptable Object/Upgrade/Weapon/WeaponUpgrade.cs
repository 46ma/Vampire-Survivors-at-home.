using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponUpgrade" , menuName = "Upgrades/Weapon Upgrade")]
public class WeaponUpgrade : UpgradeData
{
    [Header("Weapon Setting")]
    [SerializeField] WeaponData weaponData;

    public override void ApplyUpgrade(GameObject player)
    {
        
    }
}
